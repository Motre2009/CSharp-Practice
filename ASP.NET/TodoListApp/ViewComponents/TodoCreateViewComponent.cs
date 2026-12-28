using Microsoft.AspNetCore.Mvc;
using TodoListApp.Models;

namespace TodoListApp.ViewComponents;

public class TodoCreateViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View(new TodoItem());
    }
}
