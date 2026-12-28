using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Models;

public class TodoItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву задачі")]
    [StringLength(200, ErrorMessage = "Назва не може перевищувати 200 символів")]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
