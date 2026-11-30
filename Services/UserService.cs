using LibraryMvvm.Data;
using LibraryMvvm.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMvvm.Services;

public class UserService : IUserService
{
    private readonly LibraryDbContext _context;

    public UserService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users.OrderBy(u => u.Name).ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(User user)
    {
        var emailTaken = await _context.Users.AnyAsync(u => u.Email == user.Email);
        if (emailTaken)
            return ServiceResult.Fail("Já existe um usuário cadastrado com esse e-mail.");

        user.Active = true;
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
