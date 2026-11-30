using LibraryMvvm.Models;

namespace LibraryMvvm.Services;

public interface IBookService
{
    Task<List<Book>> GetAllAsync(bool onlyActive = false);
    Task<List<Book>> GetAvailableAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<List<Book>> SearchAsync(string? title, string? author, int? year);
    Task<ServiceResult> CreateAsync(Book book);
    Task<ServiceResult> DeleteAsync(int id);
}
