using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Data;
using TodoListApp.Models;

namespace TodoListApp.ViewComponents;

public class TodoListViewComponent : ViewComponent
{
    private readonly AppDbContext _db;

    public TodoListViewComponent(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync(string status = "all", string sort = "date_desc")
    {
        status = status?.ToLowerInvariant() ?? "all";
        sort = sort?.ToLowerInvariant() ?? "date_desc";

        IQueryable<TodoItem> query = _db.TodoItems.AsNoTracking();

        if (status == "completed")
        {
            query = query.Where(t => t.IsCompleted);
        }
        else if (status == "active")
        {
            query = query.Where(t => !t.IsCompleted);
        }
        else
        {
            status = "all";
        }

        if (sort != "date_asc")
        {
            sort = "date_desc";
        }

        query = sort == "date_asc"
            ? query.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id)
            : query.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);

        var model = new TodoListViewModel
        {
            Status = status,
            Sort = sort,
            Items = await query.ToListAsync()
        };

        return View(model);
    }
}
