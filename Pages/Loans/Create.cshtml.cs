using LibraryMvvm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryMvvm.Pages.Loans;

public class CreateModel : PageModel
{
    private readonly ILoanService _loanService;
    private readonly IBookService _bookService;
    private readonly IUserService _userService;

    public CreateModel(ILoanService loanService, IBookService bookService, IUserService userService)
    {
        _loanService = loanService;
        _bookService = bookService;
        _userService = userService;
    }

    [BindProperty]
    public int UserId { get; set; }

    [BindProperty]
    public int BookId { get; set; }

    public SelectList Users { get; set; } = null!;
    public SelectList Books { get; set; } = null!;

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task OnGetAsync()
    {
        await PopulateSelectListsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _loanService.CreateAsync(UserId, BookId);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message!);
            await PopulateSelectListsAsync();
            return Page();
        }

        SuccessMessage = "Empréstimo cadastrado com sucesso!";
        return RedirectToPage("Index");
    }

    private async Task PopulateSelectListsAsync()
    {
        var users = await _userService.GetAllAsync();
        var books = await _bookService.GetAvailableAsync();

        Users = new SelectList(users, "Id", "Name");
        Books = new SelectList(books, "Id", "Title");
    }
}
