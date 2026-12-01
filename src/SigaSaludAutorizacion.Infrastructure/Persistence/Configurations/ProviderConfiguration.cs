using SigaSaludAutorizacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;  

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Configurations;

public sealed class ProviderConfiguration: IEntityTypeConfiguration<Provider>
{
    public void Configure(EntityTypeBuilder<Provider> builder)
    {
        builder.ToTable("Providers");
        //builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.IdentificationNumber).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.IdentificationNumber).IsUnique();
        builder.HasOne<ProviderType>()
            .WithMany()
            .HasForeignKey(x => x.ProviderTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}