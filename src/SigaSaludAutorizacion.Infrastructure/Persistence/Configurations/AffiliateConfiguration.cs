using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public class SigaSaludAutorizationDetailConfiguration : IEntityTypeConfiguration<Affiliate>
{
    public void Configure(EntityTypeBuilder<Affiliate> builder)
    {
        builder.ToTable("Affiliates");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.IdentificationNumber).HasMaxLength(30).IsRequired();
        builder.HasOne<ContractingParty>()
        .WithMany()
        .HasForeignKey(x => x.ContractingPartyId)
        .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Broker>()
        .WithMany()
        .HasForeignKey(x => x.BrokerId)
        .OnDelete(DeleteBehavior.Restrict);

       builder.HasIndex(x => x.ContractingPartyId);
       builder.HasIndex(x => x.BrokerId);
    }
       
    
}
