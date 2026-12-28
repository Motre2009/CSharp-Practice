using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Pages.Tasks;

public class DetailsModel : PageModel
{
    private readonly TaskService _svc;

    public DetailsModel(TaskService svc)
    {
        _svc = svc;
    }

    public TaskItem Task { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken ct)
    {
        var task = await _svc.GetByIdAsync(id, ct);
        if (task is null)
            return NotFound();

        Task = task;
        return Page();
    }

    public async Task<IActionResult> OnPostChangeStatusAsync(
        int id, TaskItemStatus newStatus, CancellationToken ct)
    {
        if (!ModelState.IsValid || !Enum.IsDefined(newStatus))
            return BadRequest();

        var task = await _svc.GetByIdAsync(id, ct);
        if (task is null)
            return NotFound();

        task.Status = newStatus;
        await _svc.UpdateAsync(id, task, ct);

        TempData["SuccessMessage"] = $"Статус змінено на «{newStatus.GetDisplayText()}»";
        return RedirectToPage("./Details", new { id });
    }
}
