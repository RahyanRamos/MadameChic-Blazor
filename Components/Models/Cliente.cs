using System.ComponentModel.DataAnnotations;

namespace MadameChic_Blazor.Components.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do cliente.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "O nome deve ter de 3 a 120 caracteres.")]
    public string Nome { get; set; } = "";

    [StringLength(150, ErrorMessage = "O e-mail deve ter até 150 caracteres.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string? Email { get; set; }

    [RegularExpression(@"^\(?\d{2}\)?\s?9?\d{4}-?\d{4}$", ErrorMessage = "Informe o telefone com DDD, por exemplo (65) 99999-9999.")]
    [StringLength(20)]
    public string? Telefone { get; set; }

    [ConcurrencyCheck]
    public Guid Versao { get; set; } = Guid.NewGuid();
}
