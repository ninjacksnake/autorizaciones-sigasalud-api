using Microsoft.EntityFrameworkCore;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Infrastructure.Persistence.Context;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Repositories;

public sealed class AffiliateRepository : IAffiliateRepository
{
    private readonly SigaSaludAutorizacionDbContext _dbContext;

    public AffiliateRepository(SigaSaludAutorizacionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Affiliate?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Affiliates.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<bool> IdentificationNumberExistsAsync(
        string identificationNumber,
        Guid? excludeAffiliateId = null,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Affiliates
            .AsNoTracking()
            .AnyAsync(
                x => x.IdentificationNumber == identificationNumber &&
                     (!excludeAffiliateId.HasValue || x.Id != excludeAffiliateId.Value),
                cancellationToken);
    }

    public Task<bool> ContractingPartyExistsAndIsActiveAsync(
        Guid contractingPartyId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.ContractingParties
            .AsNoTracking()
            .AnyAsync(x => x.Id == contractingPartyId && x.IsActive, cancellationToken);
    }

    public Task<bool> BrokerExistsAndIsActiveAsync(
        Guid brokerId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Brokers
            .AsNoTracking()
            .AnyAsync(x => x.Id == brokerId && x.IsActive, cancellationToken);
    }

    public Task AddAsync(
        Affiliate affiliate,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Affiliates.AddAsync(affiliate, cancellationToken).AsTask();
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
