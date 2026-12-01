using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MadameChic_Blazor.Components.Models;

public class Venda : IValidatableObject
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione o cliente.")]
    public int ClienteId { get; set; }

    public Cliente? Cliente { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione o produto vendido.")]
    public int ProdutoId { get; set; }

    public Produto? Produto { get; set; }

    [Range(1, 1000, ErrorMessage = "A quantidade deve estar entre 1 e 1.000.")]
    public int Quantidade { get; set; } = 1;

    [Precision(10, 2)]
    [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "O valor unitário deve estar entre R$ 0,01 e R$ 99.999.999,99.")]
    public decimal ValorUnitario { get; set; }

    [Required(ErrorMessage = "Informe a data da venda.")]
    public DateTime DataVenda { get; set; } = DateTime.Today;

    [ConcurrencyCheck]
    public Guid Versao { get; set; } = Guid.NewGuid();

    [NotMapped]
    public decimal ValorTotal => Quantidade * ValorUnitario;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ValorUnitario != decimal.Round(ValorUnitario, 2))
        {
            yield return new ValidationResult("O valor unitário deve ter até duas casas decimais.", [nameof(ValorUnitario)]);
        }

        if (DataVenda.Date > DateTime.Today)
        {
            yield return new ValidationResult("A data da venda não pode estar no futuro.", [nameof(DataVenda)]);
        }
    }
}
