using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public sealed class AuthorizationDetailConfiguration : IEntityTypeConfiguration<AuthorizationDetail>
{
    public void Configure(EntityTypeBuilder<AuthorizationDetail> builder)
    {
      builder.ToTable("AuthorizationDetails", table =>
      {
          table.HasCheckConstraint("CK_AuthorizationDetails_ClaimedAmount", "[ClaimedAmount] >= 0");
          table.HasCheckConstraint("CK_AuthorizationDetails_ArsAmount" , "[ArsAmount] >= 0");
          table.HasCheckConstraint("CK_AuthorizationDetails_AffiliationAmount", "[AffiliationAmount] >= 0");
          table.HasCheckConstraint("CK_AuthorizationDetails_Distribution", "[ArsAmount] + [AffiliationAmount] = [ClaimedAmount]");
      });

      builder.HasKey(x => x.Id);
      builder.Property(x => x.ClaimedAmount).HasPrecision(18, 2).IsRequired();
      builder.Property(x => x.ArsAmount).HasPrecision(18, 2).IsRequired();
      builder.Property(x => x.AffiliateAmount).HasPrecision(18, 2).IsRequired();
      builder.HasOne<ServiceType>()
          .WithMany()
          .HasForeignKey(x => x.ServiceTypeId)
          .OnDelete(DeleteBehavior.Restrict);
      
      builder.HasIndex(x => x.ServiceTypeId);
      
    }
}