using LibraryMvvm.Models;

namespace LibraryMvvm.Services;

public interface ILoanService
{
    Task<List<Loan>> GetAllAsync();
    Task<Loan?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(int userId, int bookId);
    Task<ServiceResult> ReturnAsync(int loanId);
}
