using ContactBook.Data;
using ContactBook.Models;
using ContactBook.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactBook.Controllers;

public class ContactController : Controller
{
    private readonly AppDbContext _db;

    public ContactController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var contacts = _db.Contacts
            .AsNoTracking()
            .OrderByDescending(c => c.Id)
            .ToList();

        return View(new ContactIndexViewModel { Contacts = contacts });
    }

    public IActionResult Search(string? query)
    {
        var contacts = _db.Contacts
            .AsNoTracking()
            .OrderByDescending(c => c.Id)
            .AsEnumerable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim();
            contacts = contacts.Where(c => c.Name.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return PartialView("_ContactRows", contacts.ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Contact contact)
    {
        contact.Id = 0;
        Normalize(contact);
        ModelState.Clear();

        if (!TryValidateModel(contact))
        {
            return PartialView("_CreateResult", new CreateResultViewModel
            {
                Contact = contact,
                Created = false
            });
        }

        _db.Contacts.Add(contact);
        _db.SaveChanges();
        ModelState.Clear();

        return PartialView("_CreateResult", new CreateResultViewModel
        {
            Contact = contact,
            Count = _db.Contacts.Count(),
            Created = true
        });
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var contact = _db.Contacts
            .AsNoTracking()
            .FirstOrDefault(c => c.Id == id);

        if (contact is null)
        {
            return NotFound();
        }

        return PartialView("_EditRow", contact);
    }

    [HttpPut]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int id, Contact contact)
    {
        var existing = _db.Contacts.FirstOrDefault(c => c.Id == id);

        if (existing is null)
        {
            return NotFound();
        }

        contact.Id = id;
        Normalize(contact);
        ModelState.Clear();

        if (!TryValidateModel(contact))
        {
            return PartialView("_EditRow", contact);
        }

        existing.Name = contact.Name;
        existing.Email = contact.Email;
        existing.Phone = contact.Phone;
        _db.SaveChanges();

        return PartialView("_SingleRow", existing);
    }

    [HttpGet]
    public IActionResult Row(int id)
    {
        var contact = _db.Contacts
            .AsNoTracking()
            .FirstOrDefault(c => c.Id == id);

        if (contact is null)
        {
            return NotFound();
        }

        return PartialView("_SingleRow", contact);
    }

    private static void Normalize(Contact contact)
    {
        contact.Name = contact.Name?.Trim() ?? string.Empty;
        contact.Email = string.IsNullOrWhiteSpace(contact.Email) ? null : contact.Email.Trim();
        contact.Phone = string.IsNullOrWhiteSpace(contact.Phone) ? null : contact.Phone.Trim();
    }
}
