namespace TodoListApp.Models;

public class TodoListViewModel
{
    public string Status { get; set; } = "all";

    public string Sort { get; set; } = "date_desc";

    public List<TodoItem> Items { get; set; } = new();
}
