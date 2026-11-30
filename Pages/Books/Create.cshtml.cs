using LibraryMvvm.Models;
using LibraryMvvm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryMvvm.Pages.Books;

public class CreateModel : PageModel
{
    private readonly IBookService _bookService;

    public CreateModel(IBookService bookService)
    {
        _bookService = bookService;
    }

    [BindProperty]
    public Book Book { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public void OnGet()
    {
        Book = new Book { Year = DateTime.Now.Year };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await _bookService.CreateAsync(Book);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message!);
            return Page();
        }

        SuccessMessage = "Livro cadastrado com sucesso!";
        return RedirectToPage("Index");
    }
}
