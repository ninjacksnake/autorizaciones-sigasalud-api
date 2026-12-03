using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public sealed class ContractingPartyConfiguration : IEntityTypeConfiguration<ContractingParty>
{
    public void Configure(EntityTypeBuilder<ContractingParty> builder)
    {
        builder.ToTable("ContractingParties");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.TaxIdentificationNumber).IsRequired().HasMaxLength(20);
        builder.Property(x => x.IsActive).IsRequired();
        builder.HasIndex(x => x.TaxIdentificationNumber).IsUnique();

        builder.HasData(
            new
            {
                Id = Guid.Parse("30000000-0000-0000-0000-000000000001"),
                Code = "CTR-001",
                Name = "Corporación Industrial Dominicana SA",
                TaxIdentificationNumber = "101234567",
                IsActive = true
            },
            new
            {
                Id = Guid.Parse("30000000-0000-0000-0000-000000000002"),
                Code = "CTR-002",
                Name = "Grupo Financiero Nacional SRL",
                TaxIdentificationNumber = "102765432",
                IsActive = true
            });
    }
}
