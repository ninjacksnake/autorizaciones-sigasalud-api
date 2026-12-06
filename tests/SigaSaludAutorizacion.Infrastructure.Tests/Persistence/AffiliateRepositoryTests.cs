using Microsoft.EntityFrameworkCore;
using SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliates;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Infrastructure.Persistence.Context;
using SigaSaludAutorizacion.Infrastructure.Persistence.Repositories;

namespace SigaSaludAutorizacion.Infrastructure.Tests.Persistence;

public class AffiliateRepositoryTests
{
    private static DbContextOptions<SigaSaludAutorizacionDbContext> CreateOptions() =>
        new DbContextOptionsBuilder<SigaSaludAutorizacionDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

    [Fact]
    public async Task AffiliateRepository_CrudAndValidationChecks_ShouldWorkWithInMemoryDb()
    {
        await using var db = new SigaSaludAutorizacionDbContext(CreateOptions());

        var party = new ContractingParty("C1", "Contratante", "101");
        var broker = new Broker("B1", "Corredor", "130");
        var affiliate = new Affiliate(party.Id, broker.Id, "Ana", "Gómez", "00112233");

        db.ContractingParties.Add(party);
        db.Brokers.Add(broker);
        await db.SaveChangesAsync();

        var repo = new AffiliateRepository(db);

        Assert.True(await repo.ContractingPartyExistsAndIsActiveAsync(party.Id));
        Assert.False(await repo.ContractingPartyExistsAndIsActiveAsync(Guid.NewGuid()));
        Assert.True(await repo.BrokerExistsAndIsActiveAsync(broker.Id));
        Assert.False(await repo.BrokerExistsAndIsActiveAsync(Guid.NewGuid()));

        await repo.AddAsync(affiliate);
        await repo.SaveChangesAsync();

        var loaded = await repo.GetByIdAsync(affiliate.Id);
        Assert.NotNull(loaded);
        Assert.Equal("00112233", loaded.IdentificationNumber);

        Assert.True(await repo.IdentificationNumberExistsAsync("00112233"));
        Assert.False(await repo.IdentificationNumberExistsAsync("00112233", excludeAffiliateId: affiliate.Id));
        Assert.False(await repo.IdentificationNumberExistsAsync("99999999"));

        var inactive = new Affiliate(party.Id, broker.Id, "Carlos", "Ruiz", "00998877");
        inactive.Update(party.Id, broker.Id, "Carlos", "Ruiz", "00998877", false);
        await repo.AddAsync(inactive);
        await repo.SaveChangesAsync();

        var activeOnly = await repo.GetPagedAsync(new GetAffiliatesQuery(IsActive: true));
        Assert.Single(activeOnly.Items);
        Assert.Equal("00112233", activeOnly.Items[0].IdentificationNumber);

        var searchResult = await repo.GetPagedAsync(new GetAffiliatesQuery(
            ContractingPartyId: party.Id,
            BrokerId: broker.Id,
            Search: "Ruiz",
            Page: 1,
            PageSize: 10));
        Assert.Single(searchResult.Items);
        Assert.Equal("00998877", searchResult.Items[0].IdentificationNumber);
    }
}
