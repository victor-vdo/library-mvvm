using LibraryMvvm.Models;
using LibraryMvvm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryMvvm.Pages.Books;

public class IndexModel : PageModel
{
    private readonly IBookService _bookService;

    public IndexModel(IBookService bookService)
    {
        _bookService = bookService;
    }

    [BindProperty(SupportsGet = true)]
    public string? Title { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Author { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Year { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool OnlyActive { get; set; } = true;

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public List<Book> Books { get; set; } = new();

    public async Task OnGetAsync()
    {
        var hasFilter = !string.IsNullOrWhiteSpace(Title) || !string.IsNullOrWhiteSpace(Author) || Year.HasValue;

        Books = hasFilter
            ? await _bookService.SearchAsync(Title, Author, Year)
            : await _bookService.GetAllAsync(OnlyActive);
    }
}
