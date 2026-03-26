using DeliveryHub.Logistica.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DeliveryHub.Logistica.Infrastructure.Persistence;

public class LogisticaDbContext : DbContext
{
    public LogisticaDbContext(DbContextOptions<LogisticaDbContext> options) : base(options)
    {
    }

    public DbSet<Entregador> Entregadores { get; set; }
    public DbSet<Entrega> Entregas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica automaticamente as configs que acabamos de criar
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}