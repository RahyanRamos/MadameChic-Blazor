using MadameChic_Blazor.Components.Models;
using Microsoft.EntityFrameworkCore;

namespace MadameChic_Blazor.Data;

public class LojaDbContext(DbContextOptions<LojaDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();
}
