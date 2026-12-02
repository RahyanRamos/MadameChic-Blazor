using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MadameChic_Blazor.Components.Models;

public class Parcela
{
    public int Id { get; set; }
    public int VendaId { get; set; }
    public Venda? Venda { get; set; }
    public int Numero { get; set; }
    [Precision(13, 2)]
    public decimal Valor { get; set; }
    public DateTime Vencimento { get; set; }
    public List<Recebimento> Recebimentos { get; set; } = [];
    [NotMapped]
    public decimal ValorRecebido => Recebimentos.Sum(item => item.Valor);
    [NotMapped]
    public decimal SaldoPendente => Valor - ValorRecebido;
    [NotMapped]
    public string Situacao => SaldoPendente == 0 ? "Recebida" : Vencimento.Date < DateTime.Today
        ? "Vencida" : ValorRecebido > 0 ? "Parcial" : "Pendente";
}
