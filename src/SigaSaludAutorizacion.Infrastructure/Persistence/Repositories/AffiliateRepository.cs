using Microsoft.EntityFrameworkCore;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;
using SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliates;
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

    public async Task<PagedResult<AffiliateResponse>> GetPagedAsync(
        GetAffiliatesQuery query,
        CancellationToken cancellationToken = default)
    {
        var baseQuery = _dbContext.Affiliates.AsNoTracking();

        if (query.ContractingPartyId.HasValue)
        {
            baseQuery = baseQuery.Where(x => x.ContractingPartyId == query.ContractingPartyId.Value);
        }

        if (query.BrokerId.HasValue)
        {
            baseQuery = baseQuery.Where(x => x.BrokerId == query.BrokerId.Value);
        }

        if (query.IsActive.HasValue)
        {
            baseQuery = baseQuery.Where(x => x.IsActive == query.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            baseQuery = baseQuery.Where(x =>
                x.FirstName.Contains(term) ||
                x.LastName.Contains(term) ||
                x.IdentificationNumber.Contains(term));
        }

        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var items = await baseQuery
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new AffiliateResponse(
                x.Id,
                x.ContractingPartyId,
                x.BrokerId,
                x.FirstName,
                x.LastName,
                x.IdentificationNumber,
                x.IsActive))
            .ToListAsync(cancellationToken);

        return new PagedResult<AffiliateResponse>(items, query.Page, query.PageSize, totalCount);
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
