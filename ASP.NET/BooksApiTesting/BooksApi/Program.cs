using BooksApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<BookStore>();

var app = builder.Build();

app.MapGet("/api/books", (BookStore store) =>
{
    return Results.Ok(store.GetAll());
});

app.MapGet("/api/books/{id:int}", (int id, BookStore store) =>
{
    var book = store.GetById(id);
    if (book is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(book);
});

app.MapPost("/api/books", (BookRequest request, BookStore store) =>
{
    var errors = Validate(request);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var book = store.Add(request);
    return Results.Created($"/api/books/{book.Id}", book);
});

app.MapPut("/api/books/{id:int}", (int id, BookRequest request, BookStore store) =>
{
    var errors = Validate(request);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    if (!store.Update(id, request))
    {
        return Results.NotFound();
    }

    return Results.NoContent();
});

app.MapDelete("/api/books/{id:int}", (int id, BookStore store) =>
{
    if (!store.Delete(id))
    {
        return Results.NotFound();
    }

    return Results.NoContent();
});

app.Run();

static Dictionary<string, string[]> Validate(BookRequest request)
{
    var errors = new Dictionary<string, string[]>();

    if (string.IsNullOrWhiteSpace(request.Title))
    {
        errors[nameof(BookRequest.Title)] = ["Title is required."];
    }

    if (string.IsNullOrWhiteSpace(request.Author))
    {
        errors[nameof(BookRequest.Author)] = ["Author is required."];
    }

    return errors;
}

public partial class Program { }
