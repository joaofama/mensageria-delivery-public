using DeliveryHub.Logistica.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryHub.Logistica.Infrastructure.Persistence.Configurations;

public class EntregadorConfiguration : IEntityTypeConfiguration<Entregador>
{
    public void Configure(EntityTypeBuilder<Entregador> builder)
    {
        builder.ToTable("Entregadores");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Cpf)
            .IsRequired()
            .HasMaxLength(14); // Ex: 000.000.000-00

        builder.Property(e => e.Veiculo)
            .IsRequired()
            .HasMaxLength(50);

        // O Enum será gravado como int (0, 1, 2)
        builder.Property(e => e.Status)
            .IsRequired();

        // Precisão para GPS (Padrão Google Maps)
        builder.Property(e => e.Latitude).HasPrecision(9, 6);
        builder.Property(e => e.Longitude).HasPrecision(9, 6);
    }
}