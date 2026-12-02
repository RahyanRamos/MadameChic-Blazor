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

    [Range(1, 120, ErrorMessage = "Informe de 1 a 120 parcelas.")]
    public int NumeroParcelas { get; set; } = 1;

    [Range(1, 3650, ErrorMessage = "O intervalo deve estar entre 1 e 3.650 dias.")]
    public int IntervaloDias { get; set; } = 30;

    public DateTime PrimeiroVencimento { get; set; } = DateTime.Today;

    public List<Parcela> Parcelas { get; set; } = [];

    public List<Recebimento> Recebimentos { get; set; } = [];

    [NotMapped]
    public decimal ValorRecebido => Recebimentos.Sum(item => item.Valor);

    [NotMapped]
    public decimal SaldoPendente => ValorTotal - ValorRecebido;

    [NotMapped]
    public string Situacao => SaldoPendente == 0 ? "Recebida" : ValorRecebido > 0 ? "Parcial" : "Pendente";

    public List<Parcela> CriarParcelas()
    {
        Validator.ValidateProperty(NumeroParcelas, new ValidationContext(this) { MemberName = nameof(NumeroParcelas) });
        Validator.ValidateProperty(IntervaloDias, new ValidationContext(this) { MemberName = nameof(IntervaloDias) });
        if (PrimeiroVencimento == default || PrimeiroVencimento.Date < DataVenda.Date)
            throw new ValidationException("O primeiro vencimento deve ser igual ou posterior à data da venda.");
        if ((long)(NumeroParcelas - 1) * IntervaloDias > (DateTime.MaxValue.Date - PrimeiroVencimento.Date).Days)
            throw new ValidationException("O último vencimento ultrapassa a data máxima permitida.");
        if (ValorTotal < NumeroParcelas * 0.01m || ValorTotal != decimal.Round(ValorTotal, 2))
            throw new ValidationException("Cada parcela deve ter pelo menos R$ 0,01 e o total deve ter até duas casas decimais.");

        var centavos = ValorTotal * 100;
        var baseCentavos = decimal.Floor(centavos / NumeroParcelas);
        var extras = (int)(centavos % NumeroParcelas);
        return Enumerable.Range(0, NumeroParcelas).Select(indice => new Parcela
        {
            VendaId = Id,
            Numero = indice + 1,
            Valor = (baseCentavos + (indice < extras ? 1 : 0)) / 100,
            Vencimento = PrimeiroVencimento.Date.AddDays(indice * IntervaloDias)
        }).ToList();
    }

    public void Receber(Recebimento recebimento)
    {
        Validator.ValidateObject(recebimento, new ValidationContext(recebimento), true);
        if (recebimento.DataRecebimento.Date < DataVenda.Date)
            throw new ValidationException("O recebimento não pode ser anterior à venda.");
        var parcela = Parcelas.SingleOrDefault(item => item.Id == recebimento.ParcelaId);
        if (parcela is null)
            throw new ValidationException("Selecione uma parcela desta venda.");
        if (recebimento.Valor > parcela.SaldoPendente)
            throw new ValidationException("O valor informado ultrapassa o saldo da parcela.");
        if (recebimento.Valor > SaldoPendente)
            throw new ValidationException("O valor informado ultrapassa o saldo pendente.");
        recebimento.VendaId = Id;
        if (Recebimentos.Contains(recebimento))
            throw new ValidationException("Este recebimento já foi registrado.");
        Recebimentos.Add(recebimento);
        parcela.Recebimentos.Add(recebimento);
        Versao = Guid.NewGuid();
    }

    [NotMapped]
    public decimal ValorTotal => Quantidade * ValorUnitario;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        string? erroPlano = null;
        try { CriarParcelas(); }
        catch (ValidationException ex) { erroPlano = ex.Message; }
        if (erroPlano is not null) yield return new ValidationResult(erroPlano);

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
