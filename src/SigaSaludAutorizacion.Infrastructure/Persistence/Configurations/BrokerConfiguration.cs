using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public sealed class BrokerConfiguration : IEntityTypeConfiguration<Broker>
{
    public void Configure(EntityTypeBuilder<Broker> builder)
    {
        builder.ToTable("Brokers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.IdentificationNumber).IsRequired().HasMaxLength(20);
        builder.Property(x => x.IsActive).IsRequired();
        builder.HasIndex(x => x.IdentificationNumber).IsUnique();

        builder.HasData(
            new
            {
                Id = Guid.Parse("40000000-0000-0000-0000-000000000001"),
                Code = "BRK-001",
                Name = "Corredores de Seguros del Caribe SRL",
                IdentificationNumber = "130456789",
                IsActive = true
            },
            new
            {
                Id = Guid.Parse("40000000-0000-0000-0000-000000000002"),
                Code = "BRK-002",
                Name = "Alianza Estratégica de Seguros SA",
                IdentificationNumber = "131987654",
                IsActive = true
            });
    }
}
