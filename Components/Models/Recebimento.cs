using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MadameChic_Blazor.Components.Models;

public enum FormaPagamento { Dinheiro = 1, Pix, Debito, Credito }

public class Recebimento : IValidatableObject
{
    public int Id { get; set; }
    public int VendaId { get; set; }
    public int ParcelaId { get; set; }

    [Precision(13, 2)]
    [Range(typeof(decimal), "0.01", "99999999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Informe um valor positivo.")]
    public decimal Valor { get; set; }

    public DateTime DataRecebimento { get; set; } = DateTime.Today;

    [EnumDataType(typeof(FormaPagamento), ErrorMessage = "Selecione a forma de pagamento.")]
    public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Pix;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Valor != decimal.Round(Valor, 2))
            yield return new("O valor deve ter até duas casas decimais.", [nameof(Valor)]);
        if (DataRecebimento == default || DataRecebimento.Date > DateTime.Today)
            yield return new("Informe uma data válida, até hoje.", [nameof(DataRecebimento)]);
    }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string DescricaoForma => FormaPagamento switch
    {
        FormaPagamento.Debito => "Cartão de débito",
        FormaPagamento.Credito => "Cartão de crédito",
        _ => FormaPagamento.ToString()
    };
}
