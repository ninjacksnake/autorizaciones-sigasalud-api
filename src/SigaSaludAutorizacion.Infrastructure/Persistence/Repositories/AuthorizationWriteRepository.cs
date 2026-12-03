using Microsoft.EntityFrameworkCore;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Infrastructure.Persistence.Context;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Repositories;

public sealed class AuthorizationWriteRepository : IAuthorizationWriteRepository
{
    private readonly SigaSaludAutorizacionDbContext _dbContext;

    public AuthorizationWriteRepository(SigaSaludAutorizacionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Authorization?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Authorizations
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Authorization?> GetByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Authorizations
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.IdempotencyKey == idempotencyKey,
                cancellationToken);
    }

    public async Task<byte[]?> GetRowVersionAsync(
        Authorization authorization,
        CancellationToken cancellationToken = default)
    {
        var entry = _dbContext.Entry(authorization);
        return await Task.FromResult(entry.Property<byte[]>("RowVersion").CurrentValue);
    }

    public void SetOriginalRowVersion(Authorization authorization, byte[] rowVersion)
    {
        _dbContext.Entry(authorization).Property<byte[]>("RowVersion").OriginalValue = rowVersion;
    }

    public Task<bool> AffiliateExistsAndIsActiveAsync(
        Guid affiliateId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Affiliates
            .AsNoTracking()
            .AnyAsync(x => x.Id == affiliateId && x.IsActive, cancellationToken);
    }

    public Task<bool> ProviderExistsAndIsActiveAsync(
        Guid providerId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Providers
            .AsNoTracking()
            .AnyAsync(x => x.Id == providerId && x.IsActive, cancellationToken);
    }

    public async Task<IReadOnlySet<Guid>> GetExistingActiveServiceTypeIdsAsync(
        IEnumerable<Guid> serviceTypeIds,
        CancellationToken cancellationToken = default)
    {
        var ids = serviceTypeIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            return new HashSet<Guid>();
        }

        var found = await _dbContext.ServiceTypes
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id) && x.IsActive)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        return found.ToHashSet();
    }

    public Task AddAsync(
        Authorization authorization,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Authorizations.AddAsync(authorization, cancellationToken).AsTask();
    }

    public void ReplaceDetails(
        Authorization authorization,
        IReadOnlyCollection<AuthorizationDetail> previousDetails,
        IReadOnlyCollection<AuthorizationDetail> newDetails)
    {
        if (previousDetails.Count > 0)
        {
            _dbContext.AuthorizationDetails.RemoveRange(previousDetails);
        }

        foreach (var detail in newDetails)
        {
            _dbContext.AuthorizationDetails.Add(detail);
            _dbContext.Entry(detail).Property("AuthorizationId").CurrentValue = authorization.Id;
        }
    }

    public Task AddOutboxMessageAsync(
        OutboxMessage message,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.OutboxMessages.AddAsync(message, cancellationToken).AsTask();
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
