using LibraryMvvm.Models;
using LibraryMvvm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryMvvm.Pages.Books;

public class DeleteModel : PageModel
{
    private readonly IBookService _bookService;

    public DeleteModel(IBookService bookService)
    {
        _bookService = bookService;
    }

    [BindProperty]
    public Book Book { get; set; } = null!;

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book is null)
            return NotFound();

        Book = book;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _bookService.DeleteAsync(Book.Id);
        if (result.Success)
            SuccessMessage = "Livro removido com sucesso!";
        else
            ErrorMessage = result.Message;

        return RedirectToPage("Index");
    }
}
