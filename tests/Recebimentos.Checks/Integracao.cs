using DotNetEnv;
using DotNetEnv.Configuration;
using MadameChic_Blazor.Components.Models;
using MadameChic_Blazor.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

static class Integracao
{
    public static async Task VerificarAsync(string arquivoEnv)
    {
        if (!File.Exists(arquivoEnv)) throw new ArgumentException("Informe o caminho de um arquivo .env existente.");
        var config = new ConfigurationBuilder().AddDotNetEnv(Path.GetFullPath(arquivoEnv), LoadOptions.NoEnvVars()).Build();
        var conexao = new MySqlConnectionStringBuilder(config.GetConnectionString("MadameChic") ?? throw new InvalidOperationException("Configure a conexão MadameChic no .env."));
        // O teste cria e remove apenas um banco novo com nome aleatório, nunca o banco configurado.
        var bancoTeste = "madamechic_checks_" + Guid.NewGuid().ToString("N");
        conexao.Database = "";
        conexao.Pooling = false;
        await using var admin = new MySqlConnection(conexao.ConnectionString);
        await admin.OpenAsync();
        await using (var criar = new MySqlCommand($"CREATE DATABASE `{bancoTeste}`", admin)) await criar.ExecuteNonQueryAsync();
        try
        {
            conexao.Database = bancoTeste;
            var options = new DbContextOptionsBuilder<LojaDbContext>().UseMySQL(conexao.ConnectionString).Options;
            await using var db = new LojaDbContext(options);
            var migrador = db.GetService<IMigrator>();
            await migrador.MigrateAsync("20261202015236_AdicionarRecebimentos");
            await db.Database.ExecuteSqlRawAsync("INSERT INTO `Clientes` (`Id`, `Nome`, `Versao`) VALUES (1, 'Cliente teste', UUID());");
            await db.Database.ExecuteSqlRawAsync("INSERT INTO `Produtos` (`Id`, `Nome`, `Preco`, `Quantidade`, `Versao`) VALUES (1, 'Produto teste', 100, 20, UUID());");
            await db.Database.ExecuteSqlRawAsync("INSERT INTO `Vendas` (`Id`, `ClienteId`, `ProdutoId`, `Quantidade`, `ValorUnitario`, `DataVenda`, `Versao`) VALUES (1,1,1,1,100,CURDATE(),UUID()), (2,1,1,1,100,CURDATE(),UUID()), (3,1,1,1,100,CURDATE(),UUID());");
            await db.Database.ExecuteSqlRawAsync("INSERT INTO `Recebimentos` (`VendaId`, `Valor`, `DataRecebimento`, `FormaPagamento`) VALUES (2,30,CURDATE(),2), (3,100,CURDATE(),2);");
            await migrador.MigrateAsync();
            var antigas = await db.Vendas.Include(item => item.Recebimentos).Include(item => item.Parcelas).ThenInclude(item => item.Recebimentos).OrderBy(item => item.Id).ToListAsync();
            Check(antigas.Count == 3 && antigas.All(item => item.NumeroParcelas == 1 && item.IntervaloDias == 30 && item.Parcelas.Count == 1), "Migração das condições antigas incorreta.");
            Check(antigas.Select(item => item.SaldoPendente).SequenceEqual(new[] { 100m, 70m, 0m }), "Migração alterou os saldos antigos.");
            Check(antigas.Select(item => item.Parcelas.Single().SaldoPendente).SequenceEqual(new[] { 100m, 70m, 0m }), "Migração não vinculou os pagamentos antigos.");
            Check(await db.Recebimentos.SumAsync(item => item.Valor) == 130, "Migração alterou pagamentos existentes.");

            var nova = new Venda { ClienteId = 1, ProdutoId = 1, Quantidade = 1, ValorUnitario = 100, NumeroParcelas = 3, IntervaloDias = 15 };
            nova.Parcelas = nova.CriarParcelas();
            db.Vendas.Add(nova);
            await db.SaveChangesAsync();
            var novaId = nova.Id;
            Check(nova.Parcelas.All(item => item.Id > 0 && item.VendaId == novaId), "Geração não persistiu as parcelas.");
            db.Parcelas.RemoveRange(nova.Parcelas);
            nova.NumeroParcelas = 2;
            nova.IntervaloDias = 30;
            nova.Parcelas = nova.CriarParcelas();
            nova.Versao = Guid.NewGuid();
            await db.SaveChangesAsync();
            Check(await db.Parcelas.CountAsync(item => item.VendaId == novaId) == 2, "Edição duplicou parcelas.");
            await using var dbOutro = new LojaDbContext(options);
            var concorrente = await dbOutro.Vendas.Include(item => item.Recebimentos).Include(item => item.Parcelas).ThenInclude(item => item.Recebimentos).SingleAsync(item => item.Id == novaId);
            var parcelaId = nova.Parcelas.First().Id;
            nova.Receber(new() { ParcelaId = parcelaId, Valor = 30 });
            await db.SaveChangesAsync();
            concorrente.Receber(new() { ParcelaId = parcelaId, Valor = 30 });
            var conflito = false;
            try { await dbOutro.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { conflito = true; }
            Check(conflito, "Pagamento concorrente não foi bloqueado.");
            db.ChangeTracker.Clear();
            var salva = await db.Vendas.Include(item => item.Recebimentos).Include(item => item.Parcelas).ThenInclude(item => item.Recebimentos).SingleAsync(item => item.Id == novaId);
            Check(salva.ValorRecebido == 30 && salva.Parcelas.Single(item => item.Id == parcelaId).SaldoPendente == 20, "Rollback do conflito não preservou saldo.");
            salva.Receber(new() { ParcelaId = parcelaId, Valor = 20 });
            await db.SaveChangesAsync();
            Check(await db.Recebimentos.CountAsync(item => item.VendaId == novaId) == 2, "Registro duplicado de pagamento.");
            var listagem = await db.Parcelas.AsNoTracking().Include(item => item.Venda).ThenInclude(item => item!.Cliente).Include(item => item.Recebimentos).OrderBy(item => item.Vencimento).ToListAsync();
            Check(listagem.Count == 5 && listagem.All(item => item.Venda?.Cliente?.Nome == "Cliente teste"), "Consulta do módulo falhou.");
            db.ChangeTracker.Clear();
            var protegida = await db.Vendas.SingleAsync(item => item.Id == novaId);
            db.Vendas.Remove(protegida);
            var bloqueou = false;
            try { await db.SaveChangesAsync(); }
            catch (DbUpdateException) { bloqueou = true; }
            Check(bloqueou, "O banco permitiu excluir uma venda com pagamentos.");
            db.ChangeTracker.Clear();
            var semPagamentos = await db.Vendas.SingleAsync(item => item.Id == 1);
            db.Vendas.Remove(semPagamentos);
            await db.SaveChangesAsync();
            Check(!await db.Parcelas.AnyAsync(item => item.VendaId == 1), "Exclusão deixou parcelas órfãs.");
            await migrador.MigrateAsync("20261202015236_AdicionarRecebimentos");
            await migrador.MigrateAsync();
            Check(await db.Recebimentos.SumAsync(item => item.Valor) == 180, "Rollback/reaplicação perdeu pagamentos.");
            Console.WriteLine("MySQL: migração com dados antigos, parcelas, edição, baixa parcial, concorrência, exclusão e rollback verificados.");
        }
        finally
        {
            await using var remover = new MySqlCommand($"DROP DATABASE `{bancoTeste}`", admin);
            await remover.ExecuteNonQueryAsync();
            Console.WriteLine("Banco temporário de testes removido.");
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
