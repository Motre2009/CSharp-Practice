using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Antiforgery;
using MiniBlog.Data;
using MiniBlog.Models;
using MiniBlog.Services;
using MiniBlog.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAntiforgery();
builder.Services.AddSingleton<BlogStore>();
builder.Services.AddSingleton<ImageService>();

var app = builder.Build();

var slugPattern = new Regex(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.Compiled);
var reservedSlugs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "add",
    "q",
    "edit",
    "delete",
    "category"
};

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync(Html.ErrorPage(500, "Помилка сервера", "Щось пішло не так. Спробуйте пізніше."));
    });
});

app.UseStatusCodePages(async statusCodeContext =>
{
    var response = statusCodeContext.HttpContext.Response;
    if (response.StatusCode == StatusCodes.Status404NotFound)
    {
        response.ContentType = "text/html; charset=utf-8";
        await response.WriteAsync(Html.ErrorPage(404, "Сторінку не знайдено", "Такої сторінки не існує або її було видалено."));
    }
    else if (response.StatusCode == StatusCodes.Status405MethodNotAllowed)
    {
        response.ContentType = "text/html; charset=utf-8";
        await response.WriteAsync(Html.ErrorPage(405, "Метод не дозволено", "Для цього маршруту використано неправильний HTTP-метод."));
    }
});

app.UseStaticFiles();
app.UseAntiforgery();

app.MapGet("/", () => Results.Redirect("/posts"));

app.MapGet("/about", (IWebHostEnvironment environment) =>
{
    var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
    var path = Path.Combine(webRoot, "about.html");
    return Results.File(path, "text/html; charset=utf-8");
});

app.MapGet("/posts", (BlogStore store) =>
{
    return Html.Page(Pages.PostsIndex(store.GetPosts(), store.GetCategories()));
});

app.MapGet("/posts/add", (HttpContext context, IAntiforgery antiforgery, BlogStore store) =>
{
    var csrf = Html.AntiforgeryField(context, antiforgery);
    var html = Pages.PostForm(
        post: null,
        values: new PostFormValues(),
        categories: store.GetCategories(),
        csrfField: csrf,
        errors: Array.Empty<string>(),
        action: "/posts/add",
        heading: "Додати пост",
        submitText: "Опублікувати");
    return Html.Page(html);
});

app.MapGet("/posts/edit/{id:int}", (int id, HttpContext context, IAntiforgery antiforgery, BlogStore store) =>
{
    var post = store.GetPost(id);
    if (post is null)
    {
        return Html.NotFound("Пост не знайдено.");
    }

    var values = new PostFormValues
    {
        Title = post.Title,
        Slug = post.Slug,
        Content = post.Content,
        CategoryIds = post.CategoryIds.ToHashSet()
    };
    var csrf = Html.AntiforgeryField(context, antiforgery);
    var html = Pages.PostForm(
        post,
        values,
        store.GetCategories(),
        csrf,
        Array.Empty<string>(),
        "/posts/edit",
        "Редагувати пост",
        "Зберегти зміни");
    return Html.Page(html);
});

app.MapGet("/posts/delete", (HttpContext context, IAntiforgery antiforgery, BlogStore store) =>
{
    var csrf = Html.AntiforgeryField(context, antiforgery);
    return Html.Page(Pages.PostDeleteList(store.GetPosts(), store.GetCategories(), csrf));
});

app.MapGet("/posts/q", (string? search, BlogStore store) =>
{
    var posts = store.SearchPosts(search ?? "");
    return Html.Page(Pages.SearchPosts(search, posts, store.GetCategories()));
});

app.MapGet("/posts/category/{name}", (string name, BlogStore store) =>
{
    var category = store.GetCategoryByName(name);
    if (category is null)
    {
        return Html.NotFound("Категорію не знайдено.");
    }

    var posts = store.GetPostsByCategory(category.Id);
    return Html.Page(Pages.CategoryPosts(category, posts, store.GetCategories()));
});

app.MapGet("/posts/{id:int}", (int id, BlogStore store) =>
{
    var post = store.GetPost(id);
    if (post is null)
    {
        return Html.NotFound("Пост не знайдено.");
    }

    return Html.Page(Pages.PostDetails(post, store.GetCategories()));
});

app.MapGet("/posts/{slug}", (string slug, BlogStore store) =>
{
    var post = store.GetPostBySlug(slug);
    if (post is null)
    {
        return Html.NotFound("Пост не знайдено.");
    }

    return Html.Page(Pages.PostDetails(post, store.GetCategories()));
});

app.MapGet("/categories", (BlogStore store) =>
{
    return Html.Page(Pages.CategoryList(store.GetCategories(), store.GetPosts()));
});

app.MapGet("/categories/add", (HttpContext context, IAntiforgery antiforgery) =>
{
    var csrf = Html.AntiforgeryField(context, antiforgery);
    return Html.Page(Pages.CategoryForm(
        null,
        "",
        csrf,
        Array.Empty<string>(),
        "/categories/add",
        "Додати категорію",
        "Створити"));
});

app.MapGet("/categories/edit/{id:int}", (int id, HttpContext context, IAntiforgery antiforgery, BlogStore store) =>
{
    var category = store.GetCategory(id);
    if (category is null)
    {
        return Html.NotFound("Категорію не знайдено.");
    }

    var csrf = Html.AntiforgeryField(context, antiforgery);
    return Html.Page(Pages.CategoryForm(
        category.Id,
        category.Name,
        csrf,
        Array.Empty<string>(),
        "/categories/edit",
        "Редагувати категорію",
        "Зберегти зміни"));
});

app.MapGet("/categories/delete", (HttpContext context, IAntiforgery antiforgery, BlogStore store) =>
{
    var csrf = Html.AntiforgeryField(context, antiforgery);
    return Html.Page(Pages.CategoryDeleteList(store.GetCategories(), store.GetPosts(), csrf));
});

app.MapPost("/categories/add", async (HttpContext context, IAntiforgery antiforgery, BlogStore store) =>
{
    if (!await Html.ValidateAntiforgeryAsync(context, antiforgery))
    {
        return Html.Error(400, "Некоректний запит", "Не вдалося перевірити захист форми. Оновіть сторінку і спробуйте ще раз.");
    }

    var form = await context.Request.ReadFormAsync();
    var name = form["name"].ToString().Trim();
    var errors = ValidateCategory(name);

    if (errors.Count == 0)
    {
        var result = store.AddCategory(name);
        if (result.Status == SaveStatus.Duplicate)
        {
            errors.Add("Категорія з такою назвою вже існує.");
        }
    }

    if (errors.Count > 0)
    {
        var csrf = Html.AntiforgeryField(context, antiforgery);
        return Html.Page(Pages.CategoryForm(
            null,
            name,
            csrf,
            errors,
            "/categories/add",
            "Додати категорію",
            "Створити"), StatusCodes.Status400BadRequest);
    }

    return Results.Redirect("/categories");
});

app.MapPost("/categories/edit", async (HttpContext context, IAntiforgery antiforgery, BlogStore store) =>
{
    if (!await Html.ValidateAntiforgeryAsync(context, antiforgery))
    {
        return Html.Error(400, "Некоректний запит", "Не вдалося перевірити захист форми. Оновіть сторінку і спробуйте ще раз.");
    }

    var form = await context.Request.ReadFormAsync();
    if (!TryGetId(form, out var id))
    {
        return Html.Error(400, "Некоректний запит", "Не вказано ідентифікатор категорії.");
    }

    var category = store.GetCategory(id);
    if (category is null)
    {
        return Html.NotFound("Категорію не знайдено.");
    }

    var name = form["name"].ToString().Trim();
    var errors = ValidateCategory(name);

    if (errors.Count == 0)
    {
        var result = store.UpdateCategory(id, name);
        if (result.Status == SaveStatus.NotFound)
        {
            return Html.NotFound("Категорію не знайдено.");
        }

        if (result.Status == SaveStatus.Duplicate)
        {
            errors.Add("Категорія з такою назвою вже існує.");
        }
    }

    if (errors.Count > 0)
    {
        var csrf = Html.AntiforgeryField(context, antiforgery);
        return Html.Page(Pages.CategoryForm(
            id,
            name,
            csrf,
            errors,
            "/categories/edit",
            "Редагувати категорію",
            "Зберегти зміни"), StatusCodes.Status400BadRequest);
    }

    return Results.Redirect("/categories");
});

app.MapPost("/categories/delete/{id:int}", async (int id, HttpContext context, IAntiforgery antiforgery, BlogStore store) =>
{
    if (!await Html.ValidateAntiforgeryAsync(context, antiforgery))
    {
        return Html.Error(400, "Некоректний запит", "Не вдалося перевірити захист форми. Оновіть сторінку і спробуйте ще раз.");
    }

    if (!store.DeleteCategory(id))
    {
        return Html.NotFound("Категорію не знайдено.");
    }

    return Results.Redirect("/categories/delete");
});

app.MapPost("/posts/add", async (HttpContext context, IAntiforgery antiforgery, BlogStore store, ImageService images) =>
{
    if (!await Html.ValidateAntiforgeryAsync(context, antiforgery))
    {
        return Html.Error(400, "Некоректний запит", "Не вдалося перевірити захист форми. Оновіть сторінку і спробуйте ще раз.");
    }

    var form = await context.Request.ReadFormAsync();
    var values = ReadPostForm(form);
    var errors = ValidatePost(values.Title, values.Slug, values.Content);
    var categories = store.GetCategories();

    if (!CategoriesExist(values.CategoryIds, categories))
    {
        errors.Add("Обрано неіснуючу категорію. Оновіть сторінку і спробуйте ще раз.");
    }

    var imageFile = form.Files.GetFile("image");
    var imageError = images.Validate(imageFile, required: true);
    if (imageError is not null)
    {
        errors.Add(imageError);
    }

    if (errors.Count == 0 && store.SlugExists(values.Slug))
    {
        errors.Add("Пост із таким slug вже існує.");
    }

    if (errors.Count > 0)
    {
        var csrf = Html.AntiforgeryField(context, antiforgery);
        return Html.Page(Pages.PostForm(null, values, categories, csrf, errors, "/posts/add", "Додати пост", "Опублікувати"), StatusCodes.Status400BadRequest);
    }

    var imageUrl = await images.SaveAsync(imageFile!);
    var result = store.AddPost(values.Title, values.Slug, values.Content, values.CategoryIds, imageUrl);

    if (result.Status == SaveStatus.Duplicate)
    {
        images.DeleteIfUploaded(imageUrl);
        errors.Add("Пост із таким slug вже існує.");
        var csrf = Html.AntiforgeryField(context, antiforgery);
        return Html.Page(Pages.PostForm(null, values, store.GetCategories(), csrf, errors, "/posts/add", "Додати пост", "Опублікувати"), StatusCodes.Status400BadRequest);
    }

    return Results.Redirect($"/posts/{result.Post!.Slug}");
});

app.MapPost("/posts/edit", async (HttpContext context, IAntiforgery antiforgery, BlogStore store, ImageService images) =>
{
    if (!await Html.ValidateAntiforgeryAsync(context, antiforgery))
    {
        return Html.Error(400, "Некоректний запит", "Не вдалося перевірити захист форми. Оновіть сторінку і спробуйте ще раз.");
    }

    var form = await context.Request.ReadFormAsync();
    if (!TryGetId(form, out var id))
    {
        return Html.Error(400, "Некоректний запит", "Не вказано ідентифікатор поста.");
    }

    var existing = store.GetPost(id);
    if (existing is null)
    {
        return Html.NotFound("Пост не знайдено.");
    }

    var values = ReadPostForm(form);
    var errors = ValidatePost(values.Title, values.Slug, values.Content);
    var categories = store.GetCategories();

    if (!CategoriesExist(values.CategoryIds, categories))
    {
        errors.Add("Обрано неіснуючу категорію. Оновіть сторінку і спробуйте ще раз.");
    }

    var imageFile = form.Files.GetFile("image");
    var imageError = images.Validate(imageFile, required: false);
    if (imageError is not null)
    {
        errors.Add(imageError);
    }

    if (errors.Count == 0 && store.SlugExists(values.Slug, id))
    {
        errors.Add("Пост із таким slug вже існує.");
    }

    if (errors.Count > 0)
    {
        var csrf = Html.AntiforgeryField(context, antiforgery);
        return Html.Page(Pages.PostForm(existing, values, categories, csrf, errors, "/posts/edit", "Редагувати пост", "Зберегти зміни"), StatusCodes.Status400BadRequest);
    }

    string? newImageUrl = null;
    if (imageFile is not null && imageFile.Length > 0)
    {
        newImageUrl = await images.SaveAsync(imageFile);
    }

    var result = store.UpdatePost(id, values.Title, values.Slug, values.Content, values.CategoryIds, newImageUrl);

    if (result.Status == SaveStatus.NotFound)
    {
        if (newImageUrl is not null)
        {
            images.DeleteIfUploaded(newImageUrl);
        }

        return Html.NotFound("Пост не знайдено.");
    }

    if (result.Status == SaveStatus.Duplicate)
    {
        if (newImageUrl is not null)
        {
            images.DeleteIfUploaded(newImageUrl);
        }

        errors.Add("Пост із таким slug вже існує.");
        var csrf = Html.AntiforgeryField(context, antiforgery);
        return Html.Page(Pages.PostForm(existing, values, store.GetCategories(), csrf, errors, "/posts/edit", "Редагувати пост", "Зберегти зміни"), StatusCodes.Status400BadRequest);
    }

    if (newImageUrl is not null && !string.Equals(existing.ImageUrl, newImageUrl, StringComparison.Ordinal))
    {
        images.DeleteIfUploaded(existing.ImageUrl);
    }

    return Results.Redirect($"/posts/{result.Post!.Slug}");
});

app.MapPost("/posts/delete/{id:int}", async (int id, HttpContext context, IAntiforgery antiforgery, BlogStore store, ImageService images) =>
{
    if (!await Html.ValidateAntiforgeryAsync(context, antiforgery))
    {
        return Html.Error(400, "Некоректний запит", "Не вдалося перевірити захист форми. Оновіть сторінку і спробуйте ще раз.");
    }

    var deleted = store.DeletePost(id);
    if (deleted is null)
    {
        return Html.NotFound("Пост не знайдено.");
    }

    images.DeleteIfUploaded(deleted.ImageUrl);
    return Results.Redirect("/posts/delete");
});

app.Run();

static bool TryGetId(IFormCollection form, out int id)
{
    return int.TryParse(form["id"].ToString(), out id) && id > 0;
}

static PostFormValues ReadPostForm(IFormCollection form)
{
    var values = new PostFormValues
    {
        Title = form["title"].ToString().Trim(),
        Slug = form["slug"].ToString().Trim().ToLowerInvariant(),
        Content = form["content"].ToString().Trim()
    };

    foreach (var raw in form["categoryIds"])
    {
        if (int.TryParse(raw, out var id) && id > 0)
        {
            values.CategoryIds.Add(id);
        }
        else if (!string.IsNullOrWhiteSpace(raw))
        {
            values.CategoryIds.Add(-1);
        }
    }

    return values;
}

static bool CategoriesExist(IEnumerable<int> selectedIds, IReadOnlyList<Category> categories)
{
    var existingIds = categories.Select(category => category.Id).ToHashSet();
    return selectedIds.All(existingIds.Contains);
}

static List<string> ValidateCategory(string name)
{
    var errors = new List<string>();

    if (name.Length == 0)
    {
        errors.Add("Вкажіть назву категорії.");
    }
    else if (name.Length < 2 || name.Length > 50)
    {
        errors.Add("Назва категорії має містити від 2 до 50 символів.");
    }
    else if (name.Contains('/') || name.Contains('\\') || name.Any(char.IsControl))
    {
        errors.Add("Назва категорії не може містити символи /, \\ або керуючі символи.");
    }

    return errors;
}

List<string> ValidatePost(string title, string slug, string content)
{
    var errors = new List<string>();

    if (title.Length == 0)
    {
        errors.Add("Вкажіть заголовок поста.");
    }
    else if (title.Length < 3 || title.Length > 100)
    {
        errors.Add("Заголовок має містити від 3 до 100 символів.");
    }

    if (slug.Length == 0)
    {
        errors.Add("Вкажіть slug поста.");
    }
    else if (slug.Length > 80)
    {
        errors.Add("Slug має містити не більше 80 символів.");
    }
    else if (!slugPattern.IsMatch(slug) || !slug.Any(c => c >= 'a' && c <= 'z'))
    {
        errors.Add("Slug може містити лише малі латинські літери, цифри та дефіси, без дефісів на початку й у кінці, і має містити хоча б одну літеру.");
    }
    else if (reservedSlugs.Contains(slug))
    {
        errors.Add("Цей slug зарезервований системою. Виберіть інший.");
    }

    if (content.Length == 0)
    {
        errors.Add("Додайте текст поста.");
    }
    else if (content.Length > 5000)
    {
        errors.Add("Текст поста має містити не більше 5000 символів.");
    }

    return errors;
}
