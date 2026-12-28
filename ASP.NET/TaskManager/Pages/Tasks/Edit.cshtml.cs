using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Pages.Tasks;

public class EditModel : PageModel
{
    private readonly TaskService _svc;
    private readonly CategoryService _categorySvc;

    public EditModel(TaskService svc, CategoryService categorySvc)
    {
        _svc = svc;
        _categorySvc = categorySvc;
    }

    [BindProperty]
    public EditTaskInput Input { get; set; } = new();

    public int TaskId { get; private set; }
    public IEnumerable<SelectListItem> CategoryOptions { get; private set; } = [];
    public IEnumerable<SelectListItem> PriorityOptions { get; private set; } = [];
    public IEnumerable<SelectListItem> StatusOptions { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken ct)
    {
        var task = await _svc.GetByIdAsync(id, ct);
        if (task is null)
            return NotFound();

        TaskId = id;
        Input = new EditTaskInput
        {
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            DueDate = task.DueDate,
            CategoryId = task.CategoryId
        };

        await LoadSelectListsAsync(ct);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken ct)
    {
        TaskId = id;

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
            Status = Input.Status,
            DueDate = Input.DueDate,
            CategoryId = Input.CategoryId
        };

        var success = await _svc.UpdateAsync(id, task, ct);
        if (!success)
            return NotFound();

        TempData["SuccessMessage"] = $"Задачу «{task.Title}» оновлено";
        return RedirectToPage("./Details", new { id });
    }

    private async Task LoadSelectListsAsync(CancellationToken ct)
    {
        var categories = await _categorySvc.GetAllAsync(ct);
        CategoryOptions = categories.Select(c =>
            new SelectListItem(c.Name, c.Id.ToString()));

        PriorityOptions = Enum.GetValues<TaskPriority>()
            .Select(p => new SelectListItem(p.ToString(), p.ToString()));

        StatusOptions = Enum.GetValues<TaskItemStatus>()
            .Select(s => new SelectListItem(s.GetDisplayText(), s.ToString()));
    }
}

public class EditTaskInput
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

    [Display(Name = "Статус")]
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;

    [Display(Name = "Дедлайн")]
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Display(Name = "Категорія")]
    public int? CategoryId { get; set; }
}
