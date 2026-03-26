using DeliveryHub.Logistica.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryHub.Logistica.Infrastructure.Persistence.Configurations;

public class EntregaConfiguration : IEntityTypeConfiguration<Entrega>
{
    public void Configure(EntityTypeBuilder<Entrega> builder)
    {
        builder.ToTable("Entregas");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.EnderecoDestino)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.ValorFrete)
            .HasPrecision(18, 2);

        // Relacionamento 0..1 (Entrega pode nascer sem entregador)
        builder.HasOne(e => e.Entregador)
            .WithMany() // Entregador não tem lista de Entregas na classe dele
            .HasForeignKey(e => e.EntregadorId)
            .IsRequired(false);
    }
}