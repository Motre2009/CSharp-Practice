using System.ComponentModel.DataAnnotations;

namespace ContactBook.Models;

public class Contact
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть ім'я")]
    [StringLength(100, ErrorMessage = "Ім'я не може перевищувати 100 символів")]
    [Display(Name = "Ім'я")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Некоректний email")]
    [StringLength(100, ErrorMessage = "Email не може перевищувати 100 символів")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(20, ErrorMessage = "Телефон не може перевищувати 20 символів")]
    [RegularExpression(@"^[0-9+\-\s()]*$", ErrorMessage = "Телефон може містити лише цифри, +, -, пробіли та дужки")]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }
}
