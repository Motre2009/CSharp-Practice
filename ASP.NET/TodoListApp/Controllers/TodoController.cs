using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Data;
using TodoListApp.Models;

namespace TodoListApp.Controllers;

public class TodoController : Controller
{
    private readonly AppDbContext _db;

    public TodoController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title")] TodoItem item)
    {
        item.Title = item.Title?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            return View("~/Views/Home/Index.cshtml");
        }

        item.Id = 0;
        item.IsCompleted = false;
        item.CreatedAt = DateTime.UtcNow;
        _db.TodoItems.Add(item);
        await _db.SaveChangesAsync();

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, [Bind("Id,Title,IsCompleted")] TodoItem item)
    {
        if (id != item.Id)
        {
            return NotFound();
        }

        item.Title = item.Title?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            return View(item);
        }

        var existing = await _db.TodoItems.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Title = item.Title;
        existing.IsCompleted = item.IsCompleted;
        await _db.SaveChangesAsync();

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        _db.TodoItems.Remove(item);
        await _db.SaveChangesAsync();

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        item.IsCompleted = !item.IsCompleted;
        await _db.SaveChangesAsync();

        return RedirectToAction("Index", "Home");
    }
}
