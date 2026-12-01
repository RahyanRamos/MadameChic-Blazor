using MadameChic_Blazor.Components.Models;
using Microsoft.EntityFrameworkCore;

namespace MadameChic_Blazor.Data;

public class LojaDbContext(DbContextOptions<LojaDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();

    public DbSet<Cliente> Clientes => Set<Cliente>();

    public DbSet<Venda> Vendas => Set<Venda>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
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
