using System.ComponentModel.DataAnnotations;
using MadameChic_Blazor.Components.Models;

static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
static void Rejeita(Action action)
{
    try { action(); }
    catch (ValidationException) { return; }
    throw new Exception("Operação inválida foi aceita.");
}
static Venda Nova(decimal total, int numero = 1, int intervalo = 30) => new()
{
    Id = 7, ClienteId = 1, ProdutoId = 1, Quantidade = 1, ValorUnitario = total,
    DataVenda = DateTime.Today.AddDays(-10), NumeroParcelas = numero,
    PrimeiroVencimento = DateTime.Today, IntervaloDias = intervalo
};
var venda = Nova(100, 3, 15);
venda.Parcelas = venda.CriarParcelas();
for (int i = 0; i < venda.Parcelas.Count; i++) venda.Parcelas[i].Id = i + 1;
Check(venda.Parcelas.Select(item => item.Valor).SequenceEqual(new[] { 33.34m, 33.33m, 33.33m }), "Divisão de centavos incorreta.");
Check(venda.Parcelas[2].Vencimento == DateTime.Today.AddDays(30), "Intervalo de 15 dias incorreto.");
Check(Nova(90, 3, 30).CriarParcelas()[2].Vencimento == DateTime.Today.AddDays(60), "Intervalo de 30 dias incorreto.");
for (int n = 1; n <= 120; n++)
{
    foreach (var total in new[] { n * 0.01m, 100m, 99999999.99m })
    {
        if (total < n * 0.01m) continue;
        var plano = Nova(total, n).CriarParcelas();
        Check(plano.Count == n && plano.Sum(item => item.Valor) == total, "Total ou número de parcelas incorreto.");
        Check(plano.All(item => item.Valor >= 0.01m && item.Valor == decimal.Round(item.Valor, 2)), "Parcela inválida.");
        Check(plano.Max(item => item.Valor) - plano.Min(item => item.Valor) <= 0.01m, "Distribuição desigual.");
        Check(plano.Last().Numero == n && plano.Last().Vencimento == DateTime.Today.AddDays((n - 1) * 30), "Sequência incorreta.");
    }
}
Rejeita(() => Nova(1, 0).CriarParcelas());
Rejeita(() => Nova(1, 121).CriarParcelas());
Rejeita(() => Nova(1, 1, 0).CriarParcelas());
Rejeita(() => Nova(1, 2, 3651).CriarParcelas());
Rejeita(() => Nova(0.01m, 2).CriarParcelas());
Rejeita(() => Nova(1.001m).CriarParcelas());
var datas = Nova(100, 2);
datas.PrimeiroVencimento = datas.DataVenda.AddDays(-1);
Rejeita(() => datas.CriarParcelas());
datas.PrimeiroVencimento = default;
Rejeita(() => datas.CriarParcelas());
datas.PrimeiroVencimento = DateTime.MaxValue.Date;
Rejeita(() => datas.CriarParcelas());
var versao = venda.Versao;
var pagamento = new Recebimento { ParcelaId = 1, Valor = 10 };
venda.Receber(pagamento);
Check(venda.Versao != versao && venda.ValorRecebido == 10 && venda.SaldoPendente == 90, "Saldo da venda incorreto.");
Check(venda.Parcelas[0].SaldoPendente == 23.34m && venda.Parcelas[0].Situacao == "Parcial", "Saldo da parcela incorreto.");
Check(venda.Parcelas[1].SaldoPendente == 33.33m, "Pagamento afetou outra parcela.");
void RejeitaPagamento(Recebimento item)
{
    var antes = venda.Versao;
    var saldo = venda.SaldoPendente;
    var saldoParcela = venda.Parcelas[0].SaldoPendente;
    Rejeita(() => venda.Receber(item));
    Check(venda.Versao == antes && venda.SaldoPendente == saldo && venda.Parcelas[0].SaldoPendente == saldoParcela, "Rejeição alterou o saldo.");
}
RejeitaPagamento(pagamento);
RejeitaPagamento(new() { ParcelaId = 1, Valor = 23.35m });
RejeitaPagamento(new() { ParcelaId = 99, Valor = 1 });
RejeitaPagamento(new() { ParcelaId = 1, Valor = 0 });
RejeitaPagamento(new() { ParcelaId = 1, Valor = -1 });
RejeitaPagamento(new() { ParcelaId = 1, Valor = 0.001m });
RejeitaPagamento(new() { ParcelaId = 1, Valor = 1, DataRecebimento = DateTime.Today.AddDays(1) });
RejeitaPagamento(new() { ParcelaId = 1, Valor = 1, DataRecebimento = venda.DataVenda.AddDays(-1) });
RejeitaPagamento(new() { ParcelaId = 1, Valor = 1, DataRecebimento = default });
RejeitaPagamento(new() { ParcelaId = 1, Valor = 1, FormaPagamento = (FormaPagamento)99 });
venda.Receber(new() { ParcelaId = 1, Valor = 23.34m });
venda.Receber(new() { ParcelaId = 2, Valor = 33.33m });
venda.Receber(new() { ParcelaId = 3, Valor = 33.33m });
Check(venda.Situacao == "Recebida" && venda.Parcelas.All(item => item.Situacao == "Recebida"), "Quitação incorreta.");
RejeitaPagamento(new() { ParcelaId = 1, Valor = 1 });
var vencida = new Parcela { Valor = 50, Vencimento = DateTime.Today.AddDays(-1) };
Check(vencida.Situacao == "Vencida", "Vencimento incorreto.");
vencida.Recebimentos.Add(new() { Valor = 50 });
Check(vencida.Situacao == "Recebida", "Parcela quitada foi marcada como vencida.");
Console.WriteLine("Parcelamento e regras de recebimento: verificações concluídas com sucesso.");
if (args.Length > 0) await Integracao.VerificarAsync(args[0]);
