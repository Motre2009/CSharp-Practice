namespace MiniBlog.Data;

using MiniBlog.Models;

public enum SaveStatus
{
    Success,
    NotFound,
    Duplicate
}

public sealed class BlogStore
{
    private readonly object _sync = new();
    private readonly List<Category> _categories = new();
    private readonly List<Post> _posts = new();
    private int _nextCategoryId = 1;
    private int _nextPostId = 1;

    public BlogStore()
    {
        Seed();
    }

    public IReadOnlyList<Category> GetCategories()
    {
        lock (_sync)
        {
            return _categories
                .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .Select(CloneCategory)
                .ToList();
        }
    }

    public Category? GetCategory(int id)
    {
        lock (_sync)
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);
            return category is null ? null : CloneCategory(category);
        }
    }

    public Category? GetCategoryByName(string name)
    {
        lock (_sync)
        {
            var category = _categories.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
            return category is null ? null : CloneCategory(category);
        }
    }

    public bool CategoryNameExists(string name, int? exceptId = null)
    {
        lock (_sync)
        {
            return CategoryNameExistsLocked(name, exceptId);
        }
    }

    public (SaveStatus Status, Category? Category) AddCategory(string name)
    {
        lock (_sync)
        {
            if (CategoryNameExistsLocked(name, null))
            {
                return (SaveStatus.Duplicate, null);
            }

            var category = new Category { Id = _nextCategoryId++, Name = name };
            _categories.Add(category);
            return (SaveStatus.Success, CloneCategory(category));
        }
    }

    public (SaveStatus Status, Category? Category) UpdateCategory(int id, string name)
    {
        lock (_sync)
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);
            if (category is null)
            {
                return (SaveStatus.NotFound, null);
            }

            if (CategoryNameExistsLocked(name, id))
            {
                return (SaveStatus.Duplicate, null);
            }

            category.Name = name;
            return (SaveStatus.Success, CloneCategory(category));
        }
    }

    public bool DeleteCategory(int id)
    {
        lock (_sync)
        {
            var category = _categories.FirstOrDefault(c => c.Id == id);
            if (category is null)
            {
                return false;
            }

            _categories.Remove(category);
            foreach (var post in _posts)
            {
                post.CategoryIds.Remove(id);
            }

            return true;
        }
    }

    public IReadOnlyList<Post> GetPosts()
    {
        lock (_sync)
        {
            return SortedPostsLocked(_posts).Select(ClonePost).ToList();
        }
    }

    public IReadOnlyList<Post> GetPostsByCategory(int categoryId)
    {
        lock (_sync)
        {
            return SortedPostsLocked(_posts.Where(p => p.CategoryIds.Contains(categoryId)))
                .Select(ClonePost)
                .ToList();
        }
    }

    public IReadOnlyList<Post> SearchPosts(string query)
    {
        var text = query.Trim();

        lock (_sync)
        {
            IEnumerable<Post> posts = _posts;
            if (text.Length > 0)
            {
                posts = posts.Where(p =>
                    p.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    p.Slug.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    p.Content.Contains(text, StringComparison.OrdinalIgnoreCase));
            }

            return SortedPostsLocked(posts).Select(ClonePost).ToList();
        }
    }

    public Post? GetPost(int id)
    {
        lock (_sync)
        {
            var post = _posts.FirstOrDefault(p => p.Id == id);
            return post is null ? null : ClonePost(post);
        }
    }

    public Post? GetPostBySlug(string slug)
    {
        lock (_sync)
        {
            var post = _posts.FirstOrDefault(p => string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));
            return post is null ? null : ClonePost(post);
        }
    }

    public bool SlugExists(string slug, int? exceptId = null)
    {
        lock (_sync)
        {
            return SlugExistsLocked(slug, exceptId);
        }
    }

    public (SaveStatus Status, Post? Post) AddPost(
        string title,
        string slug,
        string content,
        IReadOnlyCollection<int> categoryIds,
        string imageUrl)
    {
        lock (_sync)
        {
            if (SlugExistsLocked(slug, null))
            {
                return (SaveStatus.Duplicate, null);
            }

            var now = DateTime.Now;
            var post = new Post
            {
                Id = _nextPostId++,
                Title = title,
                Slug = slug,
                Content = content,
                ImageUrl = imageUrl,
                CategoryIds = ExistingCategoryIdsLocked(categoryIds),
                CreatedAt = now,
                UpdatedAt = now
            };

            _posts.Add(post);
            return (SaveStatus.Success, ClonePost(post));
        }
    }

    public (SaveStatus Status, Post? Post) UpdatePost(
        int id,
        string title,
        string slug,
        string content,
        IReadOnlyCollection<int> categoryIds,
        string? newImageUrl)
    {
        lock (_sync)
        {
            var post = _posts.FirstOrDefault(p => p.Id == id);
            if (post is null)
            {
                return (SaveStatus.NotFound, null);
            }

            if (SlugExistsLocked(slug, id))
            {
                return (SaveStatus.Duplicate, null);
            }

            post.Title = title;
            post.Slug = slug;
            post.Content = content;
            post.CategoryIds = ExistingCategoryIdsLocked(categoryIds);
            if (newImageUrl is not null)
            {
                post.ImageUrl = newImageUrl;
            }

            post.UpdatedAt = DateTime.Now;
            return (SaveStatus.Success, ClonePost(post));
        }
    }

    public Post? DeletePost(int id)
    {
        lock (_sync)
        {
            var post = _posts.FirstOrDefault(p => p.Id == id);
            if (post is null)
            {
                return null;
            }

            _posts.Remove(post);
            return ClonePost(post);
        }
    }

    private bool CategoryNameExistsLocked(string name, int? exceptId)
    {
        return _categories.Any(c =>
            c.Id != exceptId &&
            string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    private bool SlugExistsLocked(string slug, int? exceptId)
    {
        return _posts.Any(p =>
            p.Id != exceptId &&
            string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));
    }

    private List<int> ExistingCategoryIdsLocked(IEnumerable<int> categoryIds)
    {
        var existing = _categories.Select(c => c.Id).ToHashSet();
        return categoryIds.Distinct().Where(existing.Contains).ToList();
    }

    private static IEnumerable<Post> SortedPostsLocked(IEnumerable<Post> posts)
    {
        return posts.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id);
    }

    private static Category CloneCategory(Category category)
    {
        return new Category { Id = category.Id, Name = category.Name };
    }

    private static Post ClonePost(Post post)
    {
        return new Post
        {
            Id = post.Id,
            Title = post.Title,
            Slug = post.Slug,
            Content = post.Content,
            ImageUrl = post.ImageUrl,
            CategoryIds = new List<int>(post.CategoryIds),
            CreatedAt = post.CreatedAt,
            UpdatedAt = post.UpdatedAt
        };
    }

    private void Seed()
    {
        var aspNet = new Category { Id = _nextCategoryId++, Name = "ASP.NET Core" };
        var csharp = new Category { Id = _nextCategoryId++, Name = "C#" };
        var web = new Category { Id = _nextCategoryId++, Name = "Веб-розробка" };
        _categories.AddRange(new[] { aspNet, csharp, web });

        var now = DateTime.Now;
        var firstDate = now.AddDays(-6);
        var secondDate = now.AddDays(-4);
        var thirdDate = now.AddDays(-2);

        _posts.AddRange(new[]
        {
            new Post
            {
                Id = _nextPostId++,
                Title = "Знайомство з ASP.NET Core Minimal API",
                Slug = "znayomstvo-z-aspnet-core-minimal-api",
                Content = """
                    Minimal API — це спосіб створити вебзастосунок на ASP.NET Core з мінімальною кількістю шаблонного коду. Маршрути описуються прямо в Program.cs за допомогою MapGet, MapPost та інших методів.

                    У цьому блозі всі сторінки формує сервер: він повертає HTML через Results API, а статичні файли — CSS, зображення та сторінку «Про блог» — роздає middleware UseStaticFiles.

                    Форми додавання й редагування захищені antiforgery-токеном, а дані перевіряються і на клієнті, і на сервері.
                    """,
                ImageUrl = "/images/post-1.svg",
                CategoryIds = new List<int> { aspNet.Id, csharp.Id },
                CreatedAt = firstDate,
                UpdatedAt = firstDate
            },
            new Post
            {
                Id = _nextPostId++,
                Title = "C# LINQ: практичні прийоми",
                Slug = "csharp-linq-praktychni-pryiomy",
                Content = """
                    LINQ дозволяє описувати вибірки даних у звичному для C# стилі. Замість ручних циклів ми пишемо ланцюжок методів Where, Select, OrderBy та FirstOrDefault.

                    У цьому проєкті LINQ активно використовується для пошуку постів, сортування за датою та фільтрації за категоріями. Оскільки даних небагато, усе зберігається в пам’яті.

                    Головне — не забувати про безпеку: будь-які дані користувача перед виводом у HTML екрануються.
                    """,
                ImageUrl = "/images/post-2.svg",
                CategoryIds = new List<int> { csharp.Id },
                CreatedAt = secondDate,
                UpdatedAt = secondDate
            },
            new Post
            {
                Id = _nextPostId++,
                Title = "Як працює HTTP і статичні файли",
                Slug = "yak-pratsiuie-http-i-statychni-faily",
                Content = """
                    Кожен запит браузера до сервера — це HTTP-запит із методом, шляхом і заголовками. Для перегляду сторінки використовується GET, а для зміни даних у наших формах — POST.

                    Статичні файли, як-от зображення або таблиці стилів, не потребують окремої логіки. Достатньо покласти їх у папку wwwroot і увімкнути UseStaticFiles.

                    Завантажені користувачем зображення зберігаються в wwwroot/uploads/posts. Перед збереженням сервер перевіряє розширення, MIME-тип, вміст файлу та його розмір.
                    """,
                ImageUrl = "/images/post-3.svg",
                CategoryIds = new List<int> { aspNet.Id, web.Id },
                CreatedAt = thirdDate,
                UpdatedAt = thirdDate
            }
        });
    }
}
