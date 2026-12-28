using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Pages.Tasks;

public class DeleteModel : PageModel
{
    private readonly TaskService _svc;

    public DeleteModel(TaskService svc)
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

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken ct)
    {
        var task = await _svc.GetByIdAsync(id, ct);
        if (task is null)
            return NotFound();

        await _svc.DeleteAsync(id, ct);
        TempData["SuccessMessage"] = $"Задачу «{task.Title}» видалено";
        return RedirectToPage("./Index");
    }
}
