using LibraryMvvm.Data;
using LibraryMvvm.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMvvm.Services;

public class BookService : IBookService
{
    private readonly LibraryDbContext _context;

    public BookService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllAsync(bool onlyActive = false)
    {
        var query = _context.Books.AsQueryable();
        if (onlyActive)
            query = query.Where(b => b.Active);

        return await query.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<List<Book>> GetAvailableAsync()
    {
        return await _context.Books
            .Where(b => b.Active && !_context.Loans.Any(l => l.BookId == b.Id && !l.Returned))
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<Book>> SearchAsync(string? title, string? author, int? year)
    {
        var query = _context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(b => b.Title.ToLower().Contains(title.ToLower()));

        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(b => b.Author.ToLower().Contains(author.ToLower()));

        if (year.HasValue)
            query = query.Where(b => b.Year == year.Value);

        return await query.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<ServiceResult> CreateAsync(Book book)
    {
        var isbnTaken = await _context.Books.AnyAsync(b => b.ISBN == book.ISBN);
        if (isbnTaken)
            return ServiceResult.Fail("Já existe um livro cadastrado com esse ISBN.");

        book.Active = true;
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null)
            return ServiceResult.Fail("Livro não encontrado.");

        var hasActiveLoan = await _context.Loans.AnyAsync(l => l.BookId == id && !l.Returned);
        if (hasActiveLoan)
            return ServiceResult.Fail("Não é possível remover: o livro está emprestado atualmente.");

        book.Active = false;
        await _context.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
