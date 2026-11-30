using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryMvvm.Models;

public class Loan
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Usuário")]
    public int UserId { get; set; }
    public User? User { get; set; }

    [Required]
    [Display(Name = "Livro")]
    public int BookId { get; set; }
    public Book? Book { get; set; }

    [Display(Name = "Data do empréstimo")]
    public DateTime LoanDate { get; set; } = DateTime.Now;

    [Display(Name = "Data prevista de devolução")]
    public DateTime DueDate { get; set; }

    [Display(Name = "Data de devolução")]
    public DateTime? ReturnDate { get; set; }

    public bool Returned { get; set; }

    [NotMapped]
    public int DaysLate => Returned || DateTime.Now.Date <= DueDate.Date
        ? 0
        : (DateTime.Now.Date - DueDate.Date).Days;

    [NotMapped]
    public string StatusMessage => Returned
        ? $"Devolvido em {ReturnDate:dd/MM/yyyy}"
        : DaysLate > 0
            ? $"Atrasado {DaysLate} dia(s)"
            : "Em dia";
}
