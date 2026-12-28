using System.Net;
using System.Net.Http.Json;
using BooksApi;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BooksApi.Tests;

public class BooksApiTests
{
    [Fact]
    public async Task GetBooks_ReturnsOkAndNonEmptyList()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/books");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var books = await response.Content.ReadFromJsonAsync<List<Book>>();
        Assert.NotNull(books);
        Assert.NotEmpty(books!);
    }

    [Fact]
    public async Task GetBook_ExistingId_ReturnsOk()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/books/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var book = await response.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(book);
        Assert.Equal(1, book!.Id);
        Assert.Equal("The Hobbit", book.Title);
        Assert.Equal("J.R.R. Tolkien", book.Author);
    }

    [Fact]
    public async Task GetBook_NonExistingId_ReturnsNotFound()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/books/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateBook_ValidData_ReturnsCreated()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var request = new BookRequest { Title = "Dune", Author = "Frank Herbert" };

        var response = await client.PostAsJsonAsync("/api/books", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdBook = await response.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(createdBook);
        Assert.True(createdBook!.Id > 0);
        Assert.Equal("Dune", createdBook.Title);
        Assert.Equal("Frank Herbert", createdBook.Author);
        Assert.Equal($"/api/books/{createdBook.Id}", response.Headers.Location?.ToString());

        var getResponse = await client.GetAsync($"/api/books/{createdBook.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Theory]
    [InlineData("", "Frank Herbert")]
    [InlineData("Dune", "")]
    [InlineData("   ", "Frank Herbert")]
    [InlineData("Dune", "   ")]
    public async Task CreateBook_EmptyTitleOrAuthor_ReturnsBadRequest(string title, string author)
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var request = new BookRequest { Title = title, Author = author };

        var response = await client.PostAsJsonAsync("/api/books", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateBook_ExistingId_ReturnsNoContent()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var request = new BookRequest { Title = "The Hobbit Updated", Author = "J.R.R. Tolkien" };

        var response = await client.PutAsJsonAsync("/api/books/1", request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync("/api/books/1");
        var updatedBook = await getResponse.Content.ReadFromJsonAsync<Book>();
        Assert.NotNull(updatedBook);
        Assert.Equal("The Hobbit Updated", updatedBook!.Title);
        Assert.Equal("J.R.R. Tolkien", updatedBook.Author);
    }

    [Fact]
    public async Task UpdateBook_NonExistingId_ReturnsNotFound()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var request = new BookRequest { Title = "Updated Title", Author = "Updated Author" };

        var response = await client.PutAsJsonAsync("/api/books/999", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("", "J.R.R. Tolkien")]
    [InlineData("The Hobbit", "")]
    [InlineData("   ", "J.R.R. Tolkien")]
    [InlineData("The Hobbit", "   ")]
    public async Task UpdateBook_EmptyTitleOrAuthor_ReturnsBadRequest(string title, string author)
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var request = new BookRequest { Title = title, Author = author };

        var response = await client.PutAsJsonAsync("/api/books/1", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DeleteBook_ReturnsNoContentAndBookIsNoLongerAvailable()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.DeleteAsync("/api/books/1");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync("/api/books/1");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
