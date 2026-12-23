using MiniBlog.Models;

namespace MiniBlog.Web;

public sealed class PostFormValues
{
    public string Title { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Content { get; set; } = "";
    public HashSet<int> CategoryIds { get; set; } = new();
}

public static class Pages
{
    public static string PostsIndex(IReadOnlyList<Post> posts, IReadOnlyList<Category> categories)
    {
        const string subtitle = "Останні публікації блогу: обирайте пост, категорію або скористайтеся пошуком.";
        return PostCollection("Усі пости", subtitle, posts, categories, "Постів поки немає.", null, null);
    }

    public static string CategoryPosts(Category category, IReadOnlyList<Post> posts, IReadOnlyList<Category> categories)
    {
        var subtitle = $"Усі публікації в категорії «{category.Name}».";
        return PostCollection($"Категорія: {category.Name}", subtitle, posts, categories, "У цій категорії ще немає постів.", null, "/categories");
    }

    public static string SearchPosts(string? query, IReadOnlyList<Post> posts, IReadOnlyList<Category> categories)
    {
        var text = (query ?? "").Trim();
        if (text.Length == 0)
        {
            return PostCollection(
                "Пошук постів",
                "Введіть запит у поле пошуку або перегляньте всі публікації.",
                posts,
                categories,
                "Постів поки немає.",
                "",
                null);
        }

        return PostCollection(
            $"Результати пошуку: «{text}»",
            $"Знайдено публікацій: {posts.Count}.",
            posts,
            categories,
            "За вашим запитом нічого не знайдено.",
            text,
            null);
    }

    public static string PostDetails(Post post, IReadOnlyList<Category> categories)
    {
        var badges = CategoryBadges(post, categories);
        var badgesBlock = string.IsNullOrEmpty(badges)
            ? ""
            : $"""<div class="d-flex flex-wrap gap-1 mb-3">{badges}</div>""";
        var updated = post.UpdatedAt > post.CreatedAt.AddSeconds(1)
            ? $" · Оновлено {Html.E(FormatDate(post.UpdatedAt))}"
            : "";

        var body = $"""
            <div class="mb-3">
                <a href="/posts" class="link-secondary text-decoration-none">&larr; До всіх постів</a>
            </div>
            <article class="bg-white border rounded-4 shadow-sm overflow-hidden">
                <img src="{Html.E(post.ImageUrl)}" class="w-100 post-hero-img" alt="{Html.E(post.Title)}">
                <div class="p-4 p-lg-5">
                    {badgesBlock}
                    <h1 class="mb-2">{Html.E(post.Title)}</h1>
                    <p class="text-muted">Опубліковано {Html.E(FormatDate(post.CreatedAt))}{updated}</p>
                    <div class="post-content fs-5">{Html.E(post.Content)}</div>
                    <div class="mt-4 pt-3 border-top d-flex flex-wrap gap-2">
                        <a href="/posts/edit/{post.Id}" class="btn btn-outline-primary">Редагувати</a>
                        <a href="/posts" class="btn btn-outline-secondary">Усі пости</a>
                    </div>
                </div>
            </article>
            """;

        return Html.Layout($"{post.Title} — Міні Блог", body);
    }

    public static string PostForm(
        Post? post,
        PostFormValues values,
        IReadOnlyList<Category> categories,
        string csrfField,
        IReadOnlyList<string> errors,
        string action,
        string heading,
        string submitText)
    {
        var isEdit = post is not null;
        var cancelUrl = post is null ? "/posts" : $"/posts/{Uri.EscapeDataString(post.Slug)}";
        var idField = isEdit ? $"""<input type="hidden" name="id" value="{post!.Id}">""" : "";
        var currentImage = isEdit
            ? $"""
                <div class="mb-2">
                    <img src="{Html.E(post!.ImageUrl)}" class="post-preview-img rounded border" alt="Поточне зображення поста">
                </div>
                """
            : "";
        var imageLabel = isEdit ? "Нове зображення (необов’язково)" : "Зображення";
        var imageHint = isEdit
            ? "Залиште поле порожнім, щоб зберегти поточне зображення. JPEG, PNG, WebP або GIF, до 2 МБ."
            : "JPEG, PNG, WebP або GIF, до 2 МБ.";
        var requiredAttribute = isEdit ? "" : " required";
        var categoryBoxes = categories.Count == 0
            ? """<div class="alert alert-warning mb-0">Категорій ще немає. <a href="/categories/add" class="alert-link">Створіть першу категорію</a>, щоб додати її до поста.</div>"""
            : $"""<div class="d-flex flex-wrap gap-3">{string.Concat(categories.Select(category => CategoryCheckbox(category, values.CategoryIds.Contains(category.Id))))}</div>""";

        var body = $"""
            <div class="row justify-content-center">
                <div class="col-lg-9">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                        <h1 class="h2 mb-0">{Html.E(heading)}</h1>
                        <a href="{Html.E(cancelUrl)}" class="link-secondary text-decoration-none">&larr; Назад</a>
                    </div>
                    <div class="card shadow-sm">
                        <div class="card-body p-4">
                            {ErrorsAlert(errors)}
                            <form method="post" action="{Html.E(action)}" enctype="multipart/form-data">
                                {csrfField}
                                {idField}
                                <div class="mb-3">
                                    <label for="post-title" class="form-label">Заголовок</label>
                                    <input id="post-title" name="title" type="text" class="form-control" value="{Html.E(values.Title)}" required minlength="3" maxlength="100">
                                </div>
                                <div class="mb-3">
                                    <label for="post-slug" class="form-label">Slug</label>
                                    <input id="post-slug" name="slug" type="text" class="form-control" value="{Html.E(values.Slug)}" required maxlength="80" pattern="[a-z0-9]+(?:-[a-z0-9]+)*">
                                    <div class="form-text">Лише малі латинські літери, цифри та дефіси, обов’язково з літерою. Наприклад: <code>mii-pershyi-post</code>. Заборонені: add, q, edit, delete, category.</div>
                                </div>
                                <div class="mb-3">
                                    <label for="post-content" class="form-label">Текст поста</label>
                                    <textarea id="post-content" name="content" class="form-control" rows="9" required maxlength="5000">{Html.E(values.Content)}</textarea>
                                </div>
                                <fieldset class="mb-3">
                                    <legend class="form-label fs-6 mb-2">Категорії <span class="text-muted fw-normal">(можна обрати кілька або жодної)</span></legend>
                                    {categoryBoxes}
                                </fieldset>
                                <div class="mb-4">
                                    <label for="post-image" class="form-label">{imageLabel}</label>
                                    {currentImage}
                                    <input id="post-image" name="image" type="file" class="form-control" accept=".jpg,.jpeg,.png,.webp,.gif,image/jpeg,image/png,image/webp,image/gif"{requiredAttribute}>
                                    <div class="form-text">{imageHint}</div>
                                </div>
                                <div class="d-flex flex-wrap gap-2">
                                    <button type="submit" class="btn btn-primary">{Html.E(submitText)}</button>
                                    <a href="{Html.E(cancelUrl)}" class="btn btn-outline-secondary">Скасувати</a>
                                </div>
                            </form>
                        </div>
                    </div>
                </div>
            </div>
            """;

        return Html.Layout($"{heading} — Міні Блог", body);
    }

    public static string PostDeleteList(IReadOnlyList<Post> posts, IReadOnlyList<Category> categories, string csrfField)
    {
        var back = """<div class="mb-3"><a href="/posts" class="link-secondary text-decoration-none">&larr; До всіх постів</a></div>""";
        var header = $"""
            {back}
            <div class="d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3 mb-4">
                <div>
                    <h1 class="h2 mb-1">Видалення постів</h1>
                    <p class="text-muted mb-0">Оберіть пост, який потрібно видалити. Цю дію не можна скасувати.</p>
                </div>
                <a href="/posts" class="btn btn-outline-secondary align-self-start">До постів</a>
            </div>
            """;

        if (posts.Count == 0)
        {
            return Html.Layout("Видалення постів — Міні Блог", $"""{header}<div class="alert alert-info">Постів для видалення немає.</div>""");
        }

        var items = string.Concat(posts.Select(post =>
        {
            var badges = CategoryBadges(post, categories);
            var badgesBlock = string.IsNullOrEmpty(badges) ? "" : $"""<div class="d-flex flex-wrap gap-1 mt-1">{badges}</div>""";
            return $"""
                <div class="list-group-item py-3">
                    <div class="d-flex flex-column flex-md-row align-items-md-center gap-3">
                        <img src="{Html.E(post.ImageUrl)}" class="post-thumb rounded border" alt="{Html.E(post.Title)}">
                        <div class="flex-grow-1">
                            <a href="/posts/{Html.E(Uri.EscapeDataString(post.Slug))}" class="fw-semibold fs-5 text-decoration-none">{Html.E(post.Title)}</a>
                            <div class="small text-muted">{Html.E(FormatDate(post.CreatedAt))}</div>
                            {badgesBlock}
                        </div>
                        <form method="post" action="/posts/delete/{post.Id}" onsubmit="return confirm('Видалити цей пост?');">
                            {csrfField}
                            <button type="submit" class="btn btn-outline-danger">Видалити</button>
                        </form>
                    </div>
                </div>
                """;
        }));

        var body = $"""
            {header}
            <div class="list-group shadow-sm">{items}</div>
            """;

        return Html.Layout("Видалення постів — Міні Блог", body);
    }

    public static string CategoryList(IReadOnlyList<Category> categories, IReadOnlyList<Post> posts)
    {
        var header = """
            <div class="d-flex flex-column flex-md-row justify-content-between align-items-md-start gap-3 mb-4">
                <div>
                    <h1 class="h2 mb-1">Категорії</h1>
                    <p class="text-muted mb-0">Натисніть на назву категорії, щоб переглянути всі її пости.</p>
                </div>
                <div class="d-flex flex-wrap gap-2">
                    <a href="/categories/add" class="btn btn-primary">Додати категорію</a>
                    <a href="/categories/delete" class="btn btn-outline-danger">Видалення</a>
                </div>
            </div>
            """;

        if (categories.Count == 0)
        {
            var emptyBody = $"""
                {header}
                <div class="alert alert-info">Категорій поки немає. <a href="/categories/add" class="alert-link">Створіть першу категорію</a>.</div>
                """;
            return Html.Layout("Категорії — Міні Блог", emptyBody);
        }

        var items = string.Concat(categories.Select(category =>
        {
            var count = posts.Count(post => post.CategoryIds.Contains(category.Id));
            var categoryUrl = Html.E(Uri.EscapeDataString(category.Name));
            return $"""
                <div class="list-group-item d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-2 py-3">
                    <div>
                        <a class="fw-semibold fs-5 text-decoration-none" href="/posts/category/{categoryUrl}">{Html.E(category.Name)}</a>
                        <span class="badge text-bg-light border ms-1">{count} {PostsWord(count)}</span>
                    </div>
                    <div class="d-flex flex-wrap gap-2">
                        <a href="/posts/category/{categoryUrl}" class="btn btn-sm btn-outline-primary">Переглянути пости</a>
                        <a href="/categories/edit/{category.Id}" class="btn btn-sm btn-outline-secondary">Редагувати</a>
                    </div>
                </div>
                """;
        }));

        var body = $"""
            {header}
            <div class="list-group shadow-sm">{items}</div>
            """;

        return Html.Layout("Категорії — Міні Блог", body);
    }

    public static string CategoryForm(
        int? id,
        string name,
        string csrfField,
        IReadOnlyList<string> errors,
        string action,
        string heading,
        string submitText)
    {
        var idField = id.HasValue ? $"""<input type="hidden" name="id" value="{id.Value}">""" : "";
        var body = $"""
            <div class="row justify-content-center">
                <div class="col-lg-7">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                        <h1 class="h2 mb-0">{Html.E(heading)}</h1>
                        <a href="/categories" class="link-secondary text-decoration-none">&larr; До категорій</a>
                    </div>
                    <div class="card shadow-sm">
                        <div class="card-body p-4">
                            {ErrorsAlert(errors)}
                            <form method="post" action="{Html.E(action)}">
                                {csrfField}
                                {idField}
                                <div class="mb-3">
                                    <label for="category-name" class="form-label">Назва категорії</label>
                                    <input id="category-name" name="name" type="text" class="form-control" value="{Html.E(name)}" required minlength="2" maxlength="50">
                                    <div class="form-text">Унікальна назва від 2 до 50 символів. Символи / і \ заборонені.</div>
                                </div>
                                <div class="d-flex flex-wrap gap-2">
                                    <button type="submit" class="btn btn-primary">{Html.E(submitText)}</button>
                                    <a href="/categories" class="btn btn-outline-secondary">Скасувати</a>
                                </div>
                            </form>
                        </div>
                    </div>
                </div>
            </div>
            """;

        return Html.Layout($"{heading} — Міні Блог", body);
    }

    public static string CategoryDeleteList(IReadOnlyList<Category> categories, IReadOnlyList<Post> posts, string csrfField)
    {
        var header = """
            <div class="mb-3">
                <a href="/categories" class="link-secondary text-decoration-none">&larr; До категорій</a>
            </div>
            <div class="d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3 mb-4">
                <div>
                    <h1 class="h2 mb-1">Видалення категорій</h1>
                    <p class="text-muted mb-0">Після видалення категорія зникне з усіх постів, але самі пости залишаться.</p>
                </div>
                <a href="/categories" class="btn btn-outline-secondary align-self-start">До категорій</a>
            </div>
            """;

        if (categories.Count == 0)
        {
            return Html.Layout("Видалення категорій — Міні Блог", $"""{header}<div class="alert alert-info">Категорій для видалення немає.</div>""");
        }

        var items = string.Concat(categories.Select(category =>
        {
            var count = posts.Count(post => post.CategoryIds.Contains(category.Id));
            return $"""
                <div class="list-group-item d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3 py-3">
                    <div>
                        <span class="fw-semibold fs-5">{Html.E(category.Name)}</span>
                        <span class="badge text-bg-light border ms-1">{count} {PostsWord(count)}</span>
                    </div>
                    <form method="post" action="/categories/delete/{category.Id}" onsubmit="return confirm('Видалити категорію? Її буде прибрано з усіх постів.');">
                        {csrfField}
                        <button type="submit" class="btn btn-outline-danger">Видалити</button>
                    </form>
                </div>
                """;
        }));

        var body = $"""
            {header}
            <div class="list-group shadow-sm">{items}</div>
            """;

        return Html.Layout("Видалення категорій — Міні Блог", body);
    }

    private static string PostCollection(
        string heading,
        string? subtitle,
        IReadOnlyList<Post> posts,
        IReadOnlyList<Category> categories,
        string emptyMessage,
        string? searchQuery,
        string? backHref)
    {
        var back = backHref is null
            ? ""
            : $"""<div class="mb-3"><a href="{Html.E(backHref)}" class="link-secondary text-decoration-none">&larr; Назад до категорій</a></div>""";
        var subtitleBlock = string.IsNullOrEmpty(subtitle)
            ? ""
            : $"""<p class="text-muted mb-0">{Html.E(subtitle)}</p>""";

        var body = $"""
            {back}
            <div class="d-flex flex-column flex-md-row justify-content-between align-items-md-center gap-3 mb-4">
                <div>
                    <h1 class="h2 mb-1">{Html.E(heading)}</h1>
                    {subtitleBlock}
                </div>
                <a href="/posts/add" class="btn btn-primary align-self-start">Додати пост</a>
            </div>
            {PostGrid(posts, categories, emptyMessage)}
            """;

        return Html.Layout($"{heading} — Міні Блог", body, searchQuery);
    }

    private static string PostGrid(IReadOnlyList<Post> posts, IReadOnlyList<Category> categories, string emptyMessage)
    {
        if (posts.Count == 0)
        {
            return $"""<div class="alert alert-info">{Html.E(emptyMessage)}</div>""";
        }

        var cards = string.Concat(posts.Select(post => PostCard(post, categories)));
        return $"""<div class="row g-4">{cards}</div>""";
    }

    private static string PostCard(Post post, IReadOnlyList<Category> categories)
    {
        var slugUrl = Html.E(Uri.EscapeDataString(post.Slug));
        var badges = CategoryBadges(post, categories);
        var badgesBlock = string.IsNullOrEmpty(badges)
            ? ""
            : $"""<div class="mb-2 d-flex flex-wrap gap-1">{badges}</div>""";

        return $"""
            <div class="col-md-6 col-lg-4">
                <article class="card h-100 shadow-sm post-card">
                    <a href="/posts/{slugUrl}">
                        <img src="{Html.E(post.ImageUrl)}" class="card-img-top post-card-img" alt="{Html.E(post.Title)}">
                    </a>
                    <div class="card-body d-flex flex-column">
                        {badgesBlock}
                        <h2 class="h5 card-title"><a class="text-decoration-none" href="/posts/{slugUrl}">{Html.E(post.Title)}</a></h2>
                        <p class="card-text text-muted small mb-3">{Html.E(FormatDate(post.CreatedAt))}</p>
                        <p class="card-text flex-grow-1">{Html.E(MakeExcerpt(post.Content, 140))}</p>
                        <a href="/posts/{slugUrl}" class="btn btn-sm btn-outline-primary align-self-start">Читати далі</a>
                    </div>
                </article>
            </div>
            """;
    }

    private static string CategoryCheckbox(Category category, bool isChecked)
    {
        var check = isChecked ? " checked" : "";
        return $"""
            <div class="form-check">
                <input class="form-check-input" type="checkbox" name="categoryIds" value="{category.Id}" id="category-{category.Id}"{check}>
                <label class="form-check-label" for="category-{category.Id}">{Html.E(category.Name)}</label>
            </div>
            """;
    }

    private static string CategoryBadges(Post post, IReadOnlyList<Category> categories)
    {
        return string.Concat(categories
            .Where(category => post.CategoryIds.Contains(category.Id))
            .Select(category =>
            {
                var categoryUrl = Html.E(Uri.EscapeDataString(category.Name));
                return $"""<a href="/posts/category/{categoryUrl}" class="badge text-bg-secondary text-decoration-none">{Html.E(category.Name)}</a>""";
            }));
    }

    private static string ErrorsAlert(IReadOnlyList<string> errors)
    {
        if (errors.Count == 0)
        {
            return "";
        }

        var items = string.Concat(errors.Select(error => $"<li>{Html.E(error)}</li>"));
        return $"""
            <div class="alert alert-danger" role="alert">
                <strong>Перевірте форму:</strong>
                <ul class="mb-0 mt-2">{items}</ul>
            </div>
            """;
    }

    private static string FormatDate(DateTime date)
    {
        return date.ToString("dd.MM.yyyy HH:mm");
    }

    private static string MakeExcerpt(string content, int maxLength)
    {
        var text = string.Join(" ", content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (text.Length <= maxLength)
        {
            return text;
        }

        return text[..maxLength].TrimEnd() + "…";
    }

    private static string PostsWord(int count)
    {
        var lastTwo = count % 100;
        var last = count % 10;

        if (last == 1 && lastTwo != 11)
        {
            return "пост";
        }

        if (last >= 2 && last <= 4 && (lastTwo < 12 || lastTwo > 14))
        {
            return "пости";
        }

        return "постів";
    }
}
