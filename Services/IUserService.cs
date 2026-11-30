using LibraryMvvm.Models;

namespace LibraryMvvm.Services;

public interface IUserService
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(User user);
}
