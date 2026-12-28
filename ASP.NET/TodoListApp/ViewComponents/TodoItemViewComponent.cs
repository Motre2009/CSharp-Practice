using Microsoft.AspNetCore.Mvc;
using TodoListApp.Models;

namespace TodoListApp.ViewComponents;

public class TodoItemViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(TodoItem item)
    {
        return View(item);
    }
}
