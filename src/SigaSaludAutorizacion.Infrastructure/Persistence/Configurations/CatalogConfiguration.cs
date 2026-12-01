using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public sealed class ProviderTypeConfiguration : IEntityTypeConfiguration<ProviderType>
{
    public void Configure(EntityTypeBuilder<ProviderType> builder)
    {
        builder.ToTable("ProviderTypes");
        // builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasData(
    new
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
        Code = "MED",
        Name = "Médico",
        IsActive = true
    },
    new
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
        Code = "CLI",
        Name = "Clínica",
        IsActive = true
    },
    new
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
        Code = "FAR",
        Name = "Farmacia",
        IsActive = true
    },
    new
    {
        Id = Guid.Parse("10000000-0000-0000-0000-000000000004"),
        Code = "LAB",
        Name = "Laboratorio",
        IsActive = true
    }
);
    }
}

public sealed class ServiceTypeConfiguration : IEntityTypeConfiguration<ServiceType>
{
    public void Configure(EntityTypeBuilder<ServiceType> builder)
    {
        builder.ToTable("ServiceTypes");
        //  builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasData(
    new
    {
        Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
        Code = "CON",
        Name = "Consulta",
        IsActive = true
    },
    new
    {
        Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
        Code = "EME",
        Name = "Emergencia",
        IsActive = true
    },
    new
    {
        Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
        Code = "HOS",
        Name = "Hospitalización",
        IsActive = true
    },
    new
    {
        Id = Guid.Parse("20000000-0000-0000-0000-000000000004"),
        Code = "LAB",
        Name = "Laboratorio",
        IsActive = true
    },
    new
    {
        Id = Guid.Parse("20000000-0000-0000-0000-000000000005"),
        Code = "IMG",
        Name = "Imágenes",
        IsActive = true
    }
);
    }
}