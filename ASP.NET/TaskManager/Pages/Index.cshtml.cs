using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Pages;

public class IndexModel : PageModel
{
    private readonly TaskService _svc;

    public IndexModel(TaskService svc)
    {
        _svc = svc;
    }

    public TaskService.TaskStats Stats { get; private set; } = new(0, 0, 0, 0);
    public List<TaskItem> RecentTasks { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        Stats = await _svc.GetStatsAsync(ct);
        RecentTasks = await _svc.GetRecentAsync(6, ct);
    }
}
