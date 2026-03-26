using DeliveryHub.Pagamentos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeliveryHub.Pagamentos.Infrastructure.Data;

public class PagamentosDbContext : DbContext
{
    public PagamentosDbContext(DbContextOptions<PagamentosDbContext> options) : base(options) { }

    public DbSet<Pagamento> Pagamentos { get; set; }
    public DbSet<PagamentoItem> PagamentoItems { get; set; }
    public DbSet<StatusPagamento> StatusPagamento { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. STATUS (LOOKUP)
        modelBuilder.Entity<StatusPagamento>(builder =>
        {
            builder.ToTable("StatusPagamento");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedNever();
            builder.Property(s => s.Descricao).IsRequired().HasMaxLength(50);
        });

        // 2. PAGAMENTO
        modelBuilder.Entity<Pagamento>(builder =>
        {
            builder.ToTable("Pagamentos");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.PedidoId).IsRequired();
            builder.Property(p => p.Valor).HasPrecision(18, 2);

            // Mapeamento do Status (FK Int)
            builder.Property(p => p.StatusId)
                .HasColumnName("Status")
                .IsRequired();

            builder.HasOne(p => p.Status)
                .WithMany()
                .HasForeignKey(p => p.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Metodo Pagamento
            builder.Property(p => p.MetodoPagamento)
                .HasColumnName("MetodoPagamento")
                .IsRequired();

            // Datas de Auditoria
            builder.Property(p => p.CriadoEm)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(p => p.AtualizadoEm).HasColumnType("datetime2");

            // ====================================================
            // NOVO MAPEAMENTO (IMPORTANTE PARA O DASHBOARD)
            // ====================================================
            builder.Property(p => p.ProcessadoEm)
                .HasColumnType("datetime2"); // Mapeia para a nova coluna SQL

            builder.Property(p => p.NomeCliente).IsRequired().HasMaxLength(255);
            builder.Property(p => p.EnderecoEntrega).IsRequired();

            // Itens
            builder.HasMany(p => p.Itens)
                .WithOne()
                .HasForeignKey("PagamentoId")
                .OnDelete(DeleteBehavior.Cascade);

            var navigation = builder.Metadata.FindNavigation(nameof(Pagamento.Itens));
            navigation?.SetPropertyAccessMode(PropertyAccessMode.Field);
        });

        // 3. PAGAMENTO ITEM
        modelBuilder.Entity<PagamentoItem>(builder =>
        {
            builder.ToTable("PagamentoItems");
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Nome).IsRequired().HasMaxLength(200);
            builder.Property(i => i.Quantidade).IsRequired();
            builder.Property(i => i.PrecoUnitario).HasPrecision(18, 2).IsRequired();
        });
    }
}