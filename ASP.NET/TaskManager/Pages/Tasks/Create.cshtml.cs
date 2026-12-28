using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Pages.Tasks;

public class CreateModel : PageModel
{
    private readonly TaskService _svc;
    private readonly CategoryService _categorySvc;

    public CreateModel(TaskService svc, CategoryService categorySvc)
    {
        _svc = svc;
        _categorySvc = categorySvc;
    }

    [BindProperty]
    public CreateTaskInput Input { get; set; } = new();

    public IEnumerable<SelectListItem> CategoryOptions { get; private set; } = [];
    public IEnumerable<SelectListItem> PriorityOptions { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        await LoadSelectListsAsync(ct);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync(ct);
            return Page();
        }

        var task = new TaskItem
        {
            Title = Input.Title.Trim(),
            Description = Input.Description,
            Priority = Input.Priority,
            Status = TaskItemStatus.Todo,
            DueDate = Input.DueDate,
            CategoryId = Input.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        await _svc.CreateAsync(task, ct);
        TempData["SuccessMessage"] = $"Задачу «{task.Title}» створено!";
        return RedirectToPage("./Index");
    }

    private async Task LoadSelectListsAsync(CancellationToken ct)
    {
        var categories = await _categorySvc.GetAllAsync(ct);
        CategoryOptions = categories.Select(c =>
            new SelectListItem(c.Name, c.Id.ToString()));

        PriorityOptions = Enum.GetValues<TaskPriority>()
            .Select(p => new SelectListItem(p.ToString(), p.ToString()));
    }
}

public class CreateTaskInput
{
    [Required(ErrorMessage = "Назва задачі обов'язкова")]
    [MaxLength(200, ErrorMessage = "Максимум 200 символів")]
    [Display(Name = "Назва")]
    public string Title { get; set; } = "";

    [MaxLength(2000)]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    [Display(Name = "Пріоритет")]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    [Display(Name = "Дедлайн")]
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Display(Name = "Категорія")]
    public int? CategoryId { get; set; }
}
