using System.ComponentModel.DataAnnotations;

namespace LibraryMvvm.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    public bool Active { get; set; } = true;

    public List<Loan> Loans { get; set; } = new();
}
