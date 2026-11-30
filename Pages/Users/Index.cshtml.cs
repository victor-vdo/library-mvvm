using LibraryMvvm.Models;
using LibraryMvvm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LibraryMvvm.Pages.Users;

public class IndexModel : PageModel
{
    private readonly IUserService _userService;

    public IndexModel(IUserService userService)
    {
        _userService = userService;
    }

    [TempData]
    public string? SuccessMessage { get; set; }

    public List<User> Users { get; set; } = new();

    public async Task OnGetAsync()
    {
        Users = await _userService.GetAllAsync();
    }
}
