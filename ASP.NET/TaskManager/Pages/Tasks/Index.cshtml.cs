using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Pages.Tasks;

public class IndexModel : PageModel
{
    private readonly TaskService _svc;
    private readonly CategoryService _categorySvc;

    public IndexModel(TaskService svc, CategoryService categorySvc)
    {
        _svc = svc;
        _categorySvc = categorySvc;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public TaskItemStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public const int PageSize = 10;

    public List<TaskItem> Tasks { get; private set; } = [];
    public int TotalCount { get; private set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    public IEnumerable<SelectListItem> StatusOptions { get; private set; } = [];
    public IEnumerable<SelectListItem> CategoryOptions { get; private set; } = [];

    public TaskService.TaskStats Stats { get; private set; } = new(0, 0, 0, 0);
    public PaginationModel Pagination => new(PageNumber, TotalPages, Search, Status, CategoryId);

    public async Task OnGetAsync(CancellationToken ct)
    {
        if (PageNumber < 1)
            PageNumber = 1;

        (Tasks, TotalCount) = await _svc.GetPagedAsync(
            Search, Status, CategoryId, PageNumber, PageSize, ct);

        Stats = await _svc.GetStatsAsync(ct);

        var categories = await _categorySvc.GetAllAsync(ct);
        CategoryOptions = categories.Select(c =>
            new SelectListItem(c.Name, c.Id.ToString()));

        StatusOptions = Enum.GetValues<TaskItemStatus>()
            .Select(s => new SelectListItem(s.GetDisplayText(), s.ToString()));
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken ct)
    {
        var success = await _svc.DeleteAsync(id, ct);
        if (success)
            TempData["SuccessMessage"] = "Задачу видалено";
        else
            TempData["ErrorMessage"] = "Задачу не знайдено";

        return RedirectToPage();
    }
}

public record PaginationModel(
    int PageNumber,
    int TotalPages,
    string? Search,
    TaskItemStatus? Status,
    int? CategoryId);

public static class TaskStatusExtensions
{
    public static string GetDisplayText(this TaskItemStatus status) => status switch
    {
        TaskItemStatus.Todo => "Очікує",
        TaskItemStatus.InProgress => "В процесі",
        TaskItemStatus.Done => "Виконано",
        TaskItemStatus.Cancelled => "Скасовано",
        _ => status.ToString()
    };

    public static string GetBadgeClass(this TaskItemStatus status) => status switch
    {
        TaskItemStatus.Todo => "secondary",
        TaskItemStatus.InProgress => "primary",
        TaskItemStatus.Done => "success",
        TaskItemStatus.Cancelled => "dark",
        _ => "light"
    };

    public static string GetPriorityBadgeClass(this TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "light text-dark",
        TaskPriority.Medium => "warning text-dark",
        TaskPriority.High => "danger",
        TaskPriority.Critical => "danger",
        _ => "secondary"
    };
}
