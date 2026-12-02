using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Context;

public sealed class SigaSaludAutorizacionDbContext(
    DbContextOptions<SigaSaludAutorizacionDbContext> options) 
    : DbContext(options)
{
    public DbSet<Authorization> Authorizations => Set<Authorization>();
    public DbSet<AuthorizationDetail> AuthorizationDetails => Set<AuthorizationDetail>();
    public DbSet<Affiliate> Affiliates => Set<Affiliate>();
    public DbSet<Broker> Brokers => Set<Broker>();
    public DbSet<Provider> Providers => Set<Provider>();
    public DbSet<ContractingParty> ContractingParties => Set<ContractingParty>();
    public DbSet<ProviderType> ProviderTypes => Set<ProviderType>();
    public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<CatalogEntity>().UseTpcMappingStrategy(); // Configuración de la estrategia TPC para CatalogEntity y sus subclases
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SigaSaludAutorizacionDbContext).Assembly);
    }
}