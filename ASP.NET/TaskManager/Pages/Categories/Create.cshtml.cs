using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Pages.Categories;

public class CreateModel : PageModel
{
    private readonly CategoryService _svc;

    public CreateModel(CategoryService svc)
    {
        _svc = svc;
    }

    [BindProperty]
    public CreateCategoryInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return Page();

        var category = new Category
        {
            Name = Input.Name.Trim(),
            Color = Input.Color
        };

        await _svc.CreateAsync(category, ct);
        TempData["SuccessMessage"] = $"Категорію «{category.Name}» створено";
        return RedirectToPage("./Index");
    }
}

public class CreateCategoryInput
{
    [Required(ErrorMessage = "Назва категорії обов'язкова")]
    [MaxLength(50, ErrorMessage = "Максимум 50 символів")]
    [Display(Name = "Назва")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Колір обов'язковий")]
    [RegularExpression(@"^#[0-9a-fA-F]{6}$", ErrorMessage = "Колір має бути у форматі #RRGGBB")]
    [Display(Name = "Колір")]
    public string Color { get; set; } = "#6c757d";
}
