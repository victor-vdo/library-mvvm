using LibraryMvvm.Data;
using LibraryMvvm.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMvvm.Services;

public class LoanService : ILoanService
{
    private const int LoanDurationDays = 7;

    private readonly LibraryDbContext _context;

    public LoanService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Loan>> GetAllAsync()
    {
        return await _context.Loans
            .Include(l => l.Book)
            .Include(l => l.User)
            .OrderByDescending(l => l.LoanDate)
            .ToListAsync();
    }

    public async Task<Loan?> GetByIdAsync(int id)
    {
        return await _context.Loans
            .Include(l => l.Book)
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(int userId, int bookId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user is null || !user.Active)
            return ServiceResult.Fail("Usuário não encontrado.");

        var book = await _context.Books.FindAsync(bookId);
        if (book is null || !book.Active)
            return ServiceResult.Fail("Livro não encontrado.");

        var alreadyLoaned = await _context.Loans.AnyAsync(l => l.BookId == bookId && !l.Returned);
        if (alreadyLoaned)
            return ServiceResult.Fail("Esse livro já está emprestado.");

        var loan = new Loan
        {
            UserId = userId,
            BookId = bookId,
            LoanDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(LoanDurationDays),
            Returned = false,
        };

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> ReturnAsync(int loanId)
    {
        var loan = await _context.Loans.FindAsync(loanId);
        if (loan is null)
            return ServiceResult.Fail("Empréstimo não encontrado.");

        if (loan.Returned)
            return ServiceResult.Fail("Esse empréstimo já foi devolvido.");

        loan.Returned = true;
        loan.ReturnDate = DateTime.Now;
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
