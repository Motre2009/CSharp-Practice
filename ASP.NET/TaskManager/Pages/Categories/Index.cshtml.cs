using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Pages.Categories;

public class IndexModel : PageModel
{
    private readonly CategoryService _svc;

    public IndexModel(CategoryService svc)
    {
        _svc = svc;
    }

    public List<Category> Categories { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        Categories = await _svc.GetAllAsync(ct);
    }
}
