using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using SigaSaludAutorizacion.Application.Abstractions.Messaging;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Policies;
using SigaSaludAutorizacion.Infrastructure.Messaging;
using SigaSaludAutorizacion.Infrastructure.Persistence.Context;
using SigaSaludAutorizacion.Infrastructure.Persistence.Repositories;
using SigaSaludAutorizacion.Infrastructure.Policies;

namespace SigaSaludAutorizacion.Infrastructure.Tests.Persistence;

public class AuthorizationWriteRepositoryAndPolicyTests
{
    private static DbContextOptions<SigaSaludAutorizacionDbContext> CreateInMemoryOptions() =>
        new DbContextOptionsBuilder<SigaSaludAutorizacionDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

    [Fact]
    public void ConfiguredCostSharingPolicyProvider_ShouldReturnConfiguredPolicy()
    {
        var provider = new ConfiguredCostSharingPolicyProvider(
            Options.Create(new CostSharingOptions { ArsPercentage = 0.80m, AffiliatePercentage = 0.20m }));

        var policy = provider.GetPolicy(Guid.NewGuid(), Guid.NewGuid());

        Assert.Equal(0.80m, policy.ArsPercentage);
        Assert.Equal(0.20m, policy.AffiliatePercentage);
    }

    [Fact]
    public async Task WriteRepository_CrudAndValidationQueries_ShouldWorkWithInMemoryDb()
    {
        var options = CreateInMemoryOptions();
        await using var db = new SigaSaludAutorizacionDbContext(options);

        var party = new ContractingParty("C1", "Contratante", "101");
        var broker = new Broker("B1", "Corredor", "130");
        var affiliate = new Affiliate(party.Id, broker.Id, "Ana", "Gómez", "001");
        var providerType = new ProviderType("CLI", "Clínica");
        var provider = new Provider(providerType.Id, "Clínica ABC", "102");
        var service1 = new ServiceType("CON", "Consulta");
        var service2 = new ServiceType("LAB", "Laboratorio");
        var inactiveService = new ServiceType("OLD", "Inactivo");
        inactiveService.Deactivate();

        db.ContractingParties.Add(party);
        db.Brokers.Add(broker);
        db.Affiliates.Add(affiliate);
        db.ProviderTypes.Add(providerType);
        db.Providers.Add(provider);
        db.ServiceTypes.AddRange(service1, service2, inactiveService);
        await db.SaveChangesAsync();

        var repo = new AuthorizationWriteRepository(db);

        Assert.True(await repo.AffiliateExistsAndIsActiveAsync(affiliate.Id));
        Assert.False(await repo.AffiliateExistsAndIsActiveAsync(Guid.NewGuid()));
        Assert.True(await repo.ProviderExistsAndIsActiveAsync(provider.Id));
        Assert.False(await repo.ProviderExistsAndIsActiveAsync(Guid.NewGuid()));

        var activeServices = await repo.GetExistingActiveServiceTypeIdsAsync(
            [service1.Id, service2.Id, inactiveService.Id, Guid.NewGuid()]);
        Assert.Equal(2, activeServices.Count);
        Assert.Contains(service1.Id, activeServices);
        Assert.Contains(service2.Id, activeServices);

        var detail1 = AuthorizationDetail.Create(service1.Id, 1000m, CostSharingPolicy.Standard);
        var authorization = Authorization.Create(affiliate.Id, provider.Id, [detail1], "idem-repo-1");

        await repo.AddAsync(authorization);
        await repo.AddOutboxMessageAsync(OutboxMessage.Create("AuthorizationCreated", "{}"));
        await repo.SaveChangesAsync();

        var byIdempotency = await repo.GetByIdempotencyKeyAsync("idem-repo-1");
        Assert.NotNull(byIdempotency);
        Assert.Equal(authorization.Id, byIdempotency.Id);

        var loaded = await repo.GetByIdWithDetailsAsync(authorization.Id);
        Assert.NotNull(loaded);
        Assert.Single(loaded.Details);

        var previous = loaded.Details.ToList();
        var replacement = new[] { AuthorizationDetail.Create(service2.Id, 500m, CostSharingPolicy.Standard) };
        loaded.Update(affiliate.Id, provider.Id, replacement);
        repo.ReplaceDetails(loaded, previous, replacement);
        await repo.SaveChangesAsync();

        var reloaded = await repo.GetByIdWithDetailsAsync(authorization.Id);
        Assert.NotNull(reloaded);
        Assert.Single(reloaded.Details);
        Assert.Equal(service2.Id, reloaded.Details.Single().ServiceTypeId);
    }

    [Fact]
    public async Task OutboxProcessor_ShouldPublishAndMarkProcessed_AndRecordFailures()
    {
        var dbOptions = CreateInMemoryOptions();
        var publisher = Substitute.For<IIntegrationEventPublisher>();

        var services = new ServiceCollection();
        services.AddSingleton(dbOptions);
        services.AddScoped(sp => new SigaSaludAutorizacionDbContext(sp.GetRequiredService<DbContextOptions<SigaSaludAutorizacionDbContext>>()));
        services.AddSingleton(publisher);
        await using var serviceProvider = services.BuildServiceProvider();

        using (var seedScope = serviceProvider.CreateScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<SigaSaludAutorizacionDbContext>();
            db.OutboxMessages.Add(OutboxMessage.Create("AuthorizationCreated", "{\"id\":1}"));
            db.OutboxMessages.Add(OutboxMessage.Create("AuthorizationUpdated", "{\"id\":2}"));
            await db.SaveChangesAsync();
        }

        publisher.PublishAsync("AuthorizationUpdated", "{\"id\":2}", Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Broker unavailable"));

        var processor = new OutboxProcessorBackgroundService(
            serviceProvider.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<OutboxProcessorBackgroundService>.Instance,
            TimeProvider.System);

        await processor.ProcessPendingMessagesAsync(CancellationToken.None);

        using var verifyScope = serviceProvider.CreateScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<SigaSaludAutorizacionDbContext>();
        var createdMsg = await verifyDb.OutboxMessages.FirstAsync(m => m.EventType == "AuthorizationCreated");
        var updatedMsg = await verifyDb.OutboxMessages.FirstAsync(m => m.EventType == "AuthorizationUpdated");

        Assert.NotNull(createdMsg.ProcessedAtUtc);
        Assert.Null(updatedMsg.ProcessedAtUtc);
        Assert.Equal(1, updatedMsg.RetryCount);
        Assert.Equal("Broker unavailable", updatedMsg.Error);
    }

    [Fact]
    public async Task LoggingIntegrationEventPublisher_ShouldCompleteSuccessfully()
    {
        var publisher = new LoggingIntegrationEventPublisher(
            NullLogger<LoggingIntegrationEventPublisher>.Instance);

        await publisher.PublishAsync("AuthorizationCreated", "{\"id\":1}", CancellationToken.None);
    }
}
