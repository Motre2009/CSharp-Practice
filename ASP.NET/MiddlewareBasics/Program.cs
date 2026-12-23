using System.Globalization;
using System.Net;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

int counter = 0;

app.Use(async (context, next) =>
{
    string? html = null;

    switch (context.Request.Path.Value)
    {
        case "/counter":
        {
            var views = Interlocked.Increment(ref counter);
            html = Page("Лічильник переглядів", $"""
                <section class="card center">
                    <p class="label">Кількість переглядів</p>
                    <div class="counter">{views}</div>
                    <p class="muted">Оновіть сторінку, щоб збільшити лічильник.</p>
                </section>
                """);
            break;
        }
        case "/date":
            html = Page("Поточна дата", $"""
                <section class="card center">
                    <p class="label">Поточна дата</p>
                    <div class="value">{DateTime.Now.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}</div>
                </section>
                """);
            break;
        case "/time":
            html = Page("Поточний час", $"""
                <section class="card center">
                    <p class="label">Поточний час</p>
                    <div class="value">{DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture)}</div>
                </section>
                """);
            break;
        case "/items":
        {
            (string Title, string Author, int Year)[] books =
            [
                ("Кобзар", "Тарас Шевченко", 1840),
                ("Лісова пісня", "Леся Українка", 1911),
                ("Захар Беркут", "Іван Франко", 1883),
                ("Тіні забутих предків", "Михайло Коцюбинський", 1911),
                ("Місто", "Валер’ян Підмогильний", 1928),
                ("Майстер і Маргарита", "Михайло Булгаков", 1967),
                ("1984", "Джордж Орвелл", 1949),
                ("Маленький принц", "Антуан де Сент-Екзюпері", 1943),
                ("Гаррі Поттер і філософський камінь", "Дж. К. Ролінґ", 1997),
                ("Дюна", "Френк Герберт", 1965)
            ];

            var items = string.Join("", books.Select(book => $"""
                <article class="item">
                    <span class="badge">{book.Year}</span>
                    <h2>{E(book.Title)}</h2>
                    <p>{E(book.Author)}</p>
                </article>
                """));

            html = Page("10 книг", $"""
                <h1>10 книг</h1>
                <div class="items">{items}</div>
                """);
            break;
        }
        case "/headers":
        {
            var rows = string.Join("", context.Request.Headers.Select(header => $"""
                <tr>
                    <th>{E(header.Key)}</th>
                    <td>{E(header.Value.ToString())}</td>
                </tr>
                """));

            html = Page("Заголовки запиту", $"""
                <h1>Заголовки HTTP-запиту</h1>
                <div class="table-wrap">
                    <table>
                        <thead>
                            <tr>
                                <th>Заголовок</th>
                                <th>Значення</th>
                            </tr>
                        </thead>
                        <tbody>{rows}</tbody>
                    </table>
                </div>
                """);
            break;
        }
        case "/profile":
        {
            var query = context.Request.Query;
            var nameMissing = string.IsNullOrWhiteSpace(query["name"]);
            var surnameMissing = string.IsNullOrWhiteSpace(query["surname"]);

            string Value(string key) => string.IsNullOrWhiteSpace(query[key]) ? "не вказано" : query[key].ToString().Trim();

            var name = Value("name");
            var surname = Value("surname");
            var age = Value("age");
            var city = Value("city");
            var profession = Value("profession");
            var hobby = Value("hobby");
            var email = Value("email");

            var fullName = (nameMissing, surnameMissing) switch
            {
                (true, true) => "Профіль користувача",
                (true, false) => surname,
                (false, true) => name,
                _ => $"{name} {surname}"
            };
            var initial = nameMissing && surnameMissing
                ? "?"
                : (nameMissing ? surname : name)[..1].ToUpperInvariant();

            html = Page("Профіль користувача", $"""
                <section class="profile">
                    <div class="avatar">{E(initial)}</div>
                    <h1>{E(fullName)}</h1>
                    <p class="muted">Профіль користувача</p>
                    <dl>
                        <div><dt>Ім’я</dt><dd>{E(name)}</dd></div>
                        <div><dt>Прізвище</dt><dd>{E(surname)}</dd></div>
                        <div><dt>Вік</dt><dd>{E(age)}</dd></div>
                        <div><dt>Місто</dt><dd>{E(city)}</dd></div>
                        <div><dt>Професія</dt><dd>{E(profession)}</dd></div>
                        <div><dt>Хобі</dt><dd>{E(hobby)}</dd></div>
                        <div><dt>Email</dt><dd>{E(email)}</dd></div>
                    </dl>
                </section>
                """);
            break;
        }
    }

    if (html is null)
    {
        await next();
        return;
    }

    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.WriteAsync(html);
});

app.Run();

static string E(string? value) => WebUtility.HtmlEncode(value ?? "");

static string Page(string title, string content) => $$"""
<!DOCTYPE html>
<html lang="uk">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>{{E(title)}}</title>
    <style>
        :root {
            color-scheme: light;
            --ink: #1f2937;
            --muted: #64748b;
            --accent: #2563eb;
            --surface: #ffffff;
            --line: #e2e8f0;
        }

        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            min-height: 100vh;
            font-family: "Segoe UI", system-ui, sans-serif;
            color: var(--ink);
            background: linear-gradient(135deg, #eef2ff, #f8fafc 55%, #ecfeff);
        }

        .container {
            width: min(920px, calc(100% - 32px));
            margin: 0 auto;
            padding: 48px 0;
        }

        h1 {
            margin: 0 0 24px;
            font-size: clamp(1.8rem, 4vw, 2.6rem);
            line-height: 1.15;
        }

        .muted {
            color: var(--muted);
        }

        .center {
            text-align: center;
        }

        .card {
            max-width: 560px;
            margin: 40px auto;
            padding: 48px 32px;
            background: var(--surface);
            border: 1px solid var(--line);
            border-radius: 24px;
            box-shadow: 0 20px 50px rgba(37, 99, 235, 0.12);
        }

        .label {
            margin: 0 0 12px;
            color: var(--muted);
            font-weight: 600;
            letter-spacing: 0.04em;
            text-transform: uppercase;
        }

        .counter {
            font-size: clamp(5rem, 18vw, 9rem);
            font-weight: 800;
            line-height: 1;
            color: var(--accent);
        }

        .value {
            font-size: clamp(2.4rem, 9vw, 4.5rem);
            font-weight: 750;
            line-height: 1.1;
            font-variant-numeric: tabular-nums;
        }

        .items {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
            gap: 16px;
        }

        .item {
            padding: 22px;
            background: var(--surface);
            border: 1px solid var(--line);
            border-radius: 18px;
            box-shadow: 0 8px 24px rgba(15, 23, 42, 0.06);
        }

        .item h2 {
            margin: 18px 0 8px;
            font-size: 1.15rem;
        }

        .item p {
            margin: 0;
            color: var(--muted);
        }

        .badge {
            display: inline-block;
            padding: 4px 10px;
            font-size: 0.82rem;
            font-weight: 700;
            color: var(--accent);
            background: #dbeafe;
            border-radius: 999px;
        }

        .table-wrap {
            overflow-x: auto;
            background: var(--surface);
            border: 1px solid var(--line);
            border-radius: 18px;
            box-shadow: 0 8px 24px rgba(15, 23, 42, 0.06);
        }

        table {
            width: 100%;
            border-collapse: collapse;
            font-size: 0.95rem;
        }

        th,
        td {
            padding: 13px 16px;
            text-align: left;
            vertical-align: top;
            border-bottom: 1px solid var(--line);
            overflow-wrap: anywhere;
        }

        thead th {
            background: #f8fafc;
            color: var(--muted);
            font-size: 0.78rem;
            letter-spacing: 0.06em;
            text-transform: uppercase;
        }

        tbody th {
            width: 36%;
            color: #334155;
            font-weight: 600;
        }

        tbody tr:last-child th,
        tbody tr:last-child td {
            border-bottom: 0;
        }

        .profile {
            max-width: 700px;
            margin: 0 auto;
            padding: 40px;
            text-align: center;
            background: var(--surface);
            border: 1px solid var(--line);
            border-radius: 24px;
            box-shadow: 0 20px 50px rgba(37, 99, 235, 0.12);
        }

        .avatar {
            display: grid;
            place-items: center;
            width: 92px;
            height: 92px;
            margin: 0 auto 18px;
            font-size: 2.3rem;
            font-weight: 800;
            color: #ffffff;
            background: linear-gradient(135deg, #2563eb, #06b6d4);
            border-radius: 50%;
        }

        .profile h1 {
            margin: 0 0 6px;
        }

        .profile > .muted {
            margin: 0 0 28px;
        }

        dl {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 12px;
            margin: 0;
            text-align: left;
        }

        dl div {
            padding: 16px 18px;
            background: #f8fafc;
            border: 1px solid var(--line);
            border-radius: 14px;
        }

        dt {
            margin-bottom: 4px;
            color: var(--muted);
            font-size: 0.78rem;
            font-weight: 700;
            letter-spacing: 0.05em;
            text-transform: uppercase;
        }

        dd {
            margin: 0;
            font-weight: 600;
            overflow-wrap: anywhere;
        }

        @media (max-width: 600px) {
            .container {
                padding: 28px 0;
            }

            .card,
            .profile {
                padding: 28px 20px;
            }

            dl {
                grid-template-columns: 1fr;
            }
        }
    </style>
</head>
<body>
    <main class="container">
        {{content}}
    </main>
</body>
</html>
""";
