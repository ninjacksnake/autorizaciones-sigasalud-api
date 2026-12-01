using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public sealed class AuthorizationConfiguration : IEntityTypeConfiguration<Authorization>
{
    public void Configure(EntityTypeBuilder<Authorization> builder)
    {
        builder.ToTable("Authorizations");
        
        builder.HasKey(x => x.Id);
       
        builder.Property(x => x.IsActive).IsRequired();
        
        builder.Property(x => x.CreatedAt).HasColumnType("datetime2").IsRequired();
       
        builder.HasOne<Affiliate>()
            .WithMany()
            .HasForeignKey(x => x.AffiliateId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne<Provider>()
            .WithMany()
            .HasForeignKey(x => x.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(x => x.Details)
            .WithOne()
            .HasForeignKey("AuthorizationId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Details)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        
        // TOKEN SQL 
        builder.Property<byte[]>("RowVersion")
            .IsRowVersion();

        builder.HasIndex(x => x.AffiliateId);
        builder.HasIndex(x => x.ProviderId);
        builder.HasIndex(x=> new { x.IsActive, x.CreatedAt });

    }
}