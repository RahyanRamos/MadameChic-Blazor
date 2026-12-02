using MadameChic_Blazor.Components.Models;
using Microsoft.EntityFrameworkCore;

namespace MadameChic_Blazor.Data;

public class LojaDbContext(DbContextOptions<LojaDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();

    public DbSet<Cliente> Clientes => Set<Cliente>();

    public DbSet<Venda> Vendas => Set<Venda>();

    public DbSet<Recebimento> Recebimentos => Set<Recebimento>();

    public DbSet<Parcela> Parcelas => Set<Parcela>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Parcela>()
            .HasOne(parcela => parcela.Venda)
            .WithMany(venda => venda.Parcelas)
            .HasForeignKey(parcela => parcela.VendaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Parcela>().HasIndex(parcela => new { parcela.VendaId, parcela.Numero }).IsUnique();

        modelBuilder.Entity<Parcela>()
            .HasMany(parcela => parcela.Recebimentos)
            .WithOne()
            .HasForeignKey(recebimento => recebimento.ParcelaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venda>()
            .HasMany(venda => venda.Recebimentos)
            .WithOne()
            .HasForeignKey(recebimento => recebimento.VendaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Um cliente tem várias vendas. Clientes com vendas não podem ser excluídos.
        modelBuilder.Entity<Venda>()
            .HasOne(venda => venda.Cliente)
            .WithMany()
            .HasForeignKey(venda => venda.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Um produto tem várias vendas. Produtos com vendas não podem ser excluídos.
        modelBuilder.Entity<Venda>()
            .HasOne(venda => venda.Produto)
            .WithMany()
            .HasForeignKey(venda => venda.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
