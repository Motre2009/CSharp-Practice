namespace TaskManager.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Color { get; set; } = "#6c757d";
    public ICollection<TaskItem> Tasks { get; set; } = [];
}
