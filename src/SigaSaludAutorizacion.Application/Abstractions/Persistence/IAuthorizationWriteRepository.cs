using SigaSaludAutorizacion.Domain.Entities;

namespace SigaSaludAutorizacion.Application.Abstractions.Persistence;

public interface IAuthorizationWriteRepository
{
    Task<Authorization?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Authorization?> GetByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    Task<byte[]?> GetRowVersionAsync(
        Authorization authorization,
        CancellationToken cancellationToken = default);

    void SetOriginalRowVersion(Authorization authorization, byte[] rowVersion);

    Task<bool> AffiliateExistsAndIsActiveAsync(
        Guid affiliateId,
        CancellationToken cancellationToken = default);

    Task<bool> ProviderExistsAndIsActiveAsync(
        Guid providerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlySet<Guid>> GetExistingActiveServiceTypeIdsAsync(
        IEnumerable<Guid> serviceTypeIds,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Authorization authorization,
        CancellationToken cancellationToken = default);

    void ReplaceDetails(
        Authorization authorization,
        IReadOnlyCollection<AuthorizationDetail> previousDetails,
        IReadOnlyCollection<AuthorizationDetail> newDetails);

    Task AddOutboxMessageAsync(
        OutboxMessage message,
        CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
