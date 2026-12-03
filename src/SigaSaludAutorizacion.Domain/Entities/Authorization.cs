using SigaSaludAutorizacion.Domain.Exceptions;

namespace SigaSaludAutorizacion.Domain.Entities;

public sealed class Authorization
{
    private readonly List<AuthorizationDetail> _details = [];
    public Guid Id { get; private set; }
    public Guid AffiliateId { get; private set; }
    public Guid ProviderId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public IReadOnlyCollection<AuthorizationDetail> Details => _details.AsReadOnly();

    private Authorization() { }

    private Authorization(
        Guid affiliateId,
        Guid providerId,
        IEnumerable<AuthorizationDetail> details,
        string? idempotencyKey)
    {
        var detailsList = ValidateArguments(affiliateId, providerId, details);

        Id = Guid.NewGuid();
        AffiliateId = affiliateId;
        ProviderId = providerId;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        IdempotencyKey = string.IsNullOrWhiteSpace(idempotencyKey)
            ? null
            : idempotencyKey.Trim();
        _details = new List<AuthorizationDetail>(detailsList);
    }

    public static Authorization Create(
        Guid affiliateId,
        Guid providerId,
        IEnumerable<AuthorizationDetail> details,
        string? idempotencyKey = null)
    {
        return new Authorization(affiliateId, providerId, details, idempotencyKey);
    }

    public void Update(
        Guid affiliateId,
        Guid providerId,
        IEnumerable<AuthorizationDetail> details)
    {
        if (!IsActive)
            throw new DomainException("No se puede modificar una autorización inactiva.");

        var detailsList = ValidateArguments(affiliateId, providerId, details);

        AffiliateId = affiliateId;
        ProviderId = providerId;
        _details.Clear();
        _details.AddRange(detailsList);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddDetail(AuthorizationDetail detail)
    {
        if (!IsActive)
            throw new DomainException("No se pueden agregar servicios a una autorización inactiva.");

        ArgumentNullException.ThrowIfNull(detail);
        _details.Add(detail);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    private static List<AuthorizationDetail> ValidateArguments(
        Guid affiliateId,
        Guid providerId,
        IEnumerable<AuthorizationDetail> details)
    {
        var detailsList = details?.ToList() ?? [];
        if (affiliateId == Guid.Empty)
            throw new DomainException("AffiliateId no puede estar vacio ");
        if (providerId == Guid.Empty)
            throw new DomainException("ProviderId no puede estar vacio ");
        if (detailsList.Count == 0)
            throw new DomainException("Una autorización debe tener al menos un detalle de autorización");

        return detailsList;
    }
}
