using LibraryMvvm.Models;
using LibraryMvvm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryMvvm.Pages.Books;

public class DetailsModel : PageModel
{
    private readonly IBookService _bookService;

    public DetailsModel(IBookService bookService)
    {
        _bookService = bookService;
    }

    public Book Book { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book is null)
            return NotFound();

        Book = book;
        return Page();
    }
}
