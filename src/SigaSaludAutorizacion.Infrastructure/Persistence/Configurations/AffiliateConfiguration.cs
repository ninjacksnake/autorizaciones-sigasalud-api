using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public sealed class AffiliateConfiguration : IEntityTypeConfiguration<Affiliate>
{
    public void Configure(EntityTypeBuilder<Affiliate> builder)
    {
        builder.ToTable("Affiliates");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.IdentificationNumber).HasMaxLength(30).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();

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
        builder.HasIndex(x => x.IdentificationNumber).IsUnique();

        builder.HasData(
            new
            {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                ContractingPartyId = Guid.Parse("30000000-0000-0000-0000-000000000001"),
                BrokerId = Guid.Parse("40000000-0000-0000-0000-000000000001"),
                FirstName = "Carlos",
                LastName = "Mendoza",
                IdentificationNumber = "00112345678",
                IsActive = true
            },
            new
            {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000002"),
                ContractingPartyId = Guid.Parse("30000000-0000-0000-0000-000000000001"),
                BrokerId = Guid.Parse("40000000-0000-0000-0000-000000000002"),
                FirstName = "María",
                LastName = "Rodríguez",
                IdentificationNumber = "00187654321",
                IsActive = true
            },
            new
            {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000003"),
                ContractingPartyId = Guid.Parse("30000000-0000-0000-0000-000000000002"),
                BrokerId = Guid.Parse("40000000-0000-0000-0000-000000000002"),
                FirstName = "Luis",
                LastName = "Peralta",
                IdentificationNumber = "40223456789",
                IsActive = true
            });
    }
}
