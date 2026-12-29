using ContactBook.Models;

namespace ContactBook.ViewModels;

public class CreateResultViewModel
{
    public Contact Contact { get; set; } = new();
    public int Count { get; set; }
    public bool Created { get; set; }
}
