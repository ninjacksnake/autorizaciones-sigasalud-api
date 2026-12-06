using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;
using SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliates;
using SigaSaludAutorizacion.Domain.Entities;

namespace SigaSaludAutorizacion.Application.Abstractions.Persistence;

public interface IAffiliateRepository
{
    Task<Affiliate?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PagedResult<AffiliateResponse>> GetPagedAsync(
        GetAffiliatesQuery query,
        CancellationToken cancellationToken = default);

    Task<bool> IdentificationNumberExistsAsync(
        string identificationNumber,
        Guid? excludeAffiliateId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ContractingPartyExistsAndIsActiveAsync(
        Guid contractingPartyId,
        CancellationToken cancellationToken = default);

    Task<bool> BrokerExistsAndIsActiveAsync(
        Guid brokerId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Affiliate affiliate,
        CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
