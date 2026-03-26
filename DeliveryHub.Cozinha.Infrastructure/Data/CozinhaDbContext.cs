using DeliveryHub.Cozinha.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeliveryHub.Cozinha.Infrastructure.Data;

public class CozinhaDbContext : DbContext
{
    public CozinhaDbContext(DbContextOptions<CozinhaDbContext> options) : base(options) { }

    public DbSet<PedidoCozinha> PedidosCozinha { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. Mapeamento da Tabela PedidosCozinha
        modelBuilder.Entity<PedidoCozinha>(builder =>
        {
            builder.ToTable("PedidosCozinha");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.PedidoId)
                .IsRequired();

            // Índice Único para PedidoId (conforme UC_PedidoId no SQL)
            builder.HasIndex(p => p.PedidoId)
                .IsUnique()
                .HasDatabaseName("UC_PedidoId");

            builder.Property(p => p.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(p => p.RecebidoEm)
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()") // Alinhado com o SQL
                .IsRequired();

            builder.Property(p => p.IniciadoEm)
                .HasColumnType("DATETIME2");

            builder.Property(p => p.FinalizadoEm)
                .HasColumnType("DATETIME2");

            builder.Property(p => p.NomeCliente)
                .HasMaxLength(255) // Alinhado com NVARCHAR(255)
                .IsRequired();

            builder.Property(p => p.EnderecoEntrega)
                .HasColumnType("NVARCHAR(MAX)") // Alinhado com NVARCHAR(MAX)
                .IsRequired();

            // Índice para performance (IX_PedidosCozinha_Status)
            builder.HasIndex(p => p.Status)
                .HasDatabaseName("IX_PedidosCozinha_Status")
                .IncludeProperties(p => new { p.RecebidoEm, p.NomeCliente });

            // Relacionamento 1:N
            builder.HasMany(p => p.Itens)
                .WithOne()
                .HasForeignKey("PedidoCozinhaId")
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 2. Mapeamento da Tabela ItensPedidoCozinha
        modelBuilder.Entity<ItemPedidoCozinha>(builder =>
        {
            builder.ToTable("ItensPedidoCozinha");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Nome)
                .HasMaxLength(200) // Alinhado com NVARCHAR(200)
                .IsRequired();

            builder.Property(i => i.Quantidade)
                .IsRequired();

            // Nota: O EF não mapeia 'CHECK (Quantidade > 0)' nativamente no Fluent API 
            // mas ele respeitará a regra do banco se você criar via SQL script.
        });
    }
}