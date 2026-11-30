using LibraryMvvm.Models;
using LibraryMvvm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryMvvm.Pages.Users;

public class CreateModel : PageModel
{
    private readonly IUserService _userService;

    public CreateModel(IUserService userService)
    {
        _userService = userService;
    }

    [BindProperty]
    public User NewUser { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var result = await _userService.CreateAsync(NewUser);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message!);
            return Page();
        }

        SuccessMessage = "Usuário cadastrado com sucesso!";
        return RedirectToPage("Index");
    }
}
