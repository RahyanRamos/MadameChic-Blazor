using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MadameChic_Blazor.Components.Models;

public class Produto : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do produto.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "O nome deve ter de 3 a 120 caracteres.")]
    public string Nome { get; set; } = "";

    [Precision(10, 2)]
    [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "O preço deve estar entre R$ 0,01 e R$ 99.999.999,99.")]
    public decimal Preco { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "A quantidade deve ser igual ou maior que zero.")]
    public int Quantidade { get; set; }

    [ConcurrencyCheck]
    public Guid Versao { get; set; } = Guid.NewGuid();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Preco != decimal.Round(Preco, 2))
        {
            yield return new ValidationResult("O preço deve ter até duas casas decimais.", [nameof(Preco)]);
        }
    }
}
