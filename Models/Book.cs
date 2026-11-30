using System.ComponentModel.DataAnnotations;

namespace LibraryMvvm.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "O autor é obrigatório.")]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ISBN é obrigatório.")]
    [StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Range(1450, 2100, ErrorMessage = "Informe um ano de publicação válido.")]
    [Display(Name = "Ano de publicação")]
    public int Year { get; set; }

    public bool Active { get; set; } = true;

    public List<Loan> Loans { get; set; } = new();
}
