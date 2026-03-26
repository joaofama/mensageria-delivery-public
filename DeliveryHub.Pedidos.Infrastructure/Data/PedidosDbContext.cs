using DeliveryHub.Pedidos.Domain.Aggregates.PedidoAggregate;
using Microsoft.EntityFrameworkCore;

namespace DeliveryHub.Pedidos.Infrastructure.Data;

public class PedidosDbContext : DbContext
{
    public PedidosDbContext(DbContextOptions<PedidosDbContext> options) : base(options) { }

    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<PedidoItem> PedidoItens { get; set; }

    // 1. NOVO: Adicionamos o DbSet para a tabela de referência
    public DbSet<StatusPedido> StatusPedido { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // =========================================================
        // 2. Configuração da Tabela de Referência (Lookup)
        // =========================================================
        modelBuilder.Entity<StatusPedido>(builder =>
        {
            builder.ToTable("StatusPedido");

            builder.HasKey(s => s.Id);

            // IMPORTANTE: Como inserimos os IDs via script (0, 1, 2...), 
            // avisamos ao EF para não tentar gerar IDs automáticos.
            builder.Property(s => s.Id)
                .ValueGeneratedNever();

            builder.Property(s => s.Descricao)
                .IsRequired()
                .HasMaxLength(50);
        });

        // =========================================================
        // 3. Configuração do Pedido (Aggregate Root)
        // =========================================================
        modelBuilder.Entity<Pedido>(builder =>
        {
            builder.ToTable("Pedidos");
            builder.HasKey(p => p.Id);

            // Propriedades Simples
            builder.Property(p => p.ClienteNome).HasMaxLength(100).IsRequired();
            builder.Property(p => p.CriadoEm).IsRequired();
            builder.Property(p => p.EnderecoEntrega).IsRequired();
            builder.Property(p => p.MetodoPagamento).IsRequired();
            builder.Property(p => p.ValorTotal).HasColumnType("decimal(18,2)");

            // --- CONFIGURAÇÃO DO STATUS (SEM ENUM) ---

            // Mapeia a propriedade int "StatusId" para a coluna "Status" do banco
            builder.Property(p => p.StatusId)
                .HasColumnName("Status")
                .IsRequired();

            // Configura o relacionamento (Foreign Key)
            builder.HasOne(p => p.Status)       // Propriedade de Navegação (Objeto)
                .WithMany()                     // StatusPedido não tem lista de pedidos
                .HasForeignKey(p => p.StatusId) // A chave é o INT
                .OnDelete(DeleteBehavior.Restrict); // Evita deletar um Status se houver pedidos nele

            // -----------------------------------------

            // Configuração dos Itens (HasMany)
            builder.HasMany(p => p.Itens)
                .WithOne()
                .HasForeignKey("PedidoId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(p => p.Itens)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        // =========================================================
        // 4. Configuração do PedidoItem
        // =========================================================
        modelBuilder.Entity<PedidoItem>(builder =>
        {
            builder.ToTable("PedidoItens");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.NomeProduto)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("NomeProduto");

            builder.Property(i => i.PrecoUnitario)
                .HasPrecision(18, 2)
                .HasColumnName("PrecoUnitario");

            builder.Property(i => i.Quantidade)
                .IsRequired()
                .HasColumnName("Quantidade");
        });

        base.OnModelCreating(modelBuilder);
    }
}