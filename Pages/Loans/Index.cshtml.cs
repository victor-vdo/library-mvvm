using LibraryMvvm.Models;
using LibraryMvvm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryMvvm.Pages.Loans;

public class IndexModel : PageModel
{
    private readonly ILoanService _loanService;

    public IndexModel(ILoanService loanService)
    {
        _loanService = loanService;
    }

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public List<Loan> Loans { get; set; } = new();

    public async Task OnGetAsync()
    {
        Loans = await _loanService.GetAllAsync();
    }

    public async Task<IActionResult> OnPostReturnAsync(int id)
    {
        var result = await _loanService.ReturnAsync(id);
        if (result.Success)
            SuccessMessage = "Livro devolvido com sucesso!";
        else
            ErrorMessage = result.Message;

        return RedirectToPage();
    }
}
