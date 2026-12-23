using System.Net;
using Microsoft.AspNetCore.Antiforgery;

namespace MiniBlog.Web;

public static class Html
{
    public static string E(string? value)
    {
        return WebUtility.HtmlEncode(value ?? "");
    }

    public static IResult Page(string html, int statusCode = 200)
    {
        return Results.Content(html, "text/html; charset=utf-8", statusCode: statusCode);
    }

    public static IResult Error(int statusCode, string title, string message)
    {
        return Page(ErrorPage(statusCode, title, message), statusCode);
    }

    public static IResult NotFound(string message)
    {
        return Error(StatusCodes.Status404NotFound, "Сторінку не знайдено", message);
    }

    public static string ErrorPage(int statusCode, string title, string message)
    {
        var body = $"""
            <div class="text-center py-5">
                <div class="display-1 fw-bold text-secondary">{statusCode}</div>
                <h1 class="h2 mb-3">{E(title)}</h1>
                <p class="text-muted mb-4">{E(message)}</p>
                <a href="/posts" class="btn btn-primary">До всіх постів</a>
            </div>
            """;

        return Layout($"{statusCode} — {title}", body);
    }

    public static string AntiforgeryField(HttpContext context, IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(context);
        return $"<input type=\"hidden\" name=\"{E(tokens.FormFieldName)}\" value=\"{E(tokens.RequestToken)}\">";
    }

    public static async Task<bool> ValidateAntiforgeryAsync(HttpContext context, IAntiforgery antiforgery)
    {
        try
        {
            await antiforgery.ValidateRequestAsync(context);
            return true;
        }
        catch (AntiforgeryValidationException)
        {
            return false;
        }
    }

    public static string Layout(string title, string content, string? searchQuery = null)
    {
        var searchValue = E(searchQuery);

        return $"""
            <!DOCTYPE html>
            <html lang="uk">
            <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1">
                <title>{E(title)}</title>
                <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
                <link href="/css/site.css" rel="stylesheet">
            </head>
            <body class="d-flex flex-column min-vh-100 bg-light">
                <nav class="navbar navbar-expand-lg navbar-dark bg-dark mb-4">
                    <div class="container">
                        <a class="navbar-brand fw-semibold" href="/posts">Міні Блог</a>
                        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#mainNav" aria-controls="mainNav" aria-expanded="false" aria-label="Навігація">
                            <span class="navbar-toggler-icon"></span>
                        </button>
                        <div class="collapse navbar-collapse" id="mainNav">
                            <ul class="navbar-nav me-auto mb-2 mb-lg-0">
                                <li class="nav-item"><a class="nav-link" href="/posts">Пости</a></li>
                                <li class="nav-item"><a class="nav-link" href="/categories">Категорії</a></li>
                                <li class="nav-item"><a class="nav-link" href="/posts/add">Додати пост</a></li>
                                <li class="nav-item"><a class="nav-link" href="/about">Про блог</a></li>
                            </ul>
                            <form class="d-flex" role="search" method="get" action="/posts/q">
                                <input class="form-control me-2" type="search" name="search" value="{searchValue}" placeholder="Пошук постів..." aria-label="Пошук постів">
                                <button class="btn btn-outline-light" type="submit">Знайти</button>
                            </form>
                        </div>
                    </div>
                </nav>
                <main class="container flex-grow-1 pb-5">
                    {content}
                </main>
                <footer class="border-top py-3 mt-auto text-muted small">
                    <div class="container d-flex flex-wrap justify-content-between gap-2">
                        <span>Міні Блог — навчальний проєкт на ASP.NET Core Minimal API</span>
                        <a href="/about" class="link-secondary">Про блог</a>
                    </div>
                </footer>
                <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
            </body>
            </html>
            """;
    }
}
