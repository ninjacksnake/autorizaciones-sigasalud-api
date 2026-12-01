using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public class ContractingPartyConfiguration : IEntityTypeConfiguration<ContractingParty>
{
    public void Configure(EntityTypeBuilder<ContractingParty> builder)
    {
       builder.ToTable("ContractingParties");
       builder.HasKey(x => x.Id);
       builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
       builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
       builder.Property(x => x.TaxIdentificationNumber).IsRequired().HasMaxLength(20);
       builder.Property(x => x.IsActive).IsRequired();
       builder.HasIndex(x => x.TaxIdentificationNumber).IsUnique();
    }
}