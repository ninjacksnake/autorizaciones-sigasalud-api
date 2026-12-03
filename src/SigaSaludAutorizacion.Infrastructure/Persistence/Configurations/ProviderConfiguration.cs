using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public sealed class ProviderConfiguration : IEntityTypeConfiguration<Provider>
{
    public void Configure(EntityTypeBuilder<Provider> builder)
    {
        builder.ToTable("Providers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.IdentificationNumber).HasMaxLength(30).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.HasIndex(x => x.IdentificationNumber).IsUnique();

        builder.HasOne<ProviderType>()
            .WithMany()
            .HasForeignKey(x => x.ProviderTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new
            {
                Id = Guid.Parse("60000000-0000-0000-0000-000000000001"),
                ProviderTypeId = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                Name = "Dr. Alejandro Gómez (Cardiología)",
                IdentificationNumber = "40111223344",
                IsActive = true
            },
            new
            {
                Id = Guid.Parse("60000000-0000-0000-0000-000000000002"),
                ProviderTypeId = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                Name = "Clínica Centro Médico Integral",
                IdentificationNumber = "101556677",
                IsActive = true
            },
            new
            {
                Id = Guid.Parse("60000000-0000-0000-0000-000000000003"),
                ProviderTypeId = Guid.Parse("10000000-0000-0000-0000-000000000003"),
                Name = "Farmacia Salud Total",
                IdentificationNumber = "130889900",
                IsActive = true
            },
            new
            {
                Id = Guid.Parse("60000000-0000-0000-0000-000000000004"),
                ProviderTypeId = Guid.Parse("10000000-0000-0000-0000-000000000004"),
                Name = "Laboratorio Clínico Referencia",
                IdentificationNumber = "101990011",
                IsActive = true
            });
    }
}
