using SigaSaludAutorizacion.Domain.Exceptions;

namespace SigaSaludAutorizacion.Domain.Entities;

public sealed class Authorization
{
    private readonly List<AuthorizationDetail> _details = [];
public Guid Id { get; private set; }
    public Guid AffiliateId { get; private set; }
    public Guid ProviderId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; } // Fecha de creación de la autorización Formato UTC
    public IReadOnlyCollection<AuthorizationDetail> Details => _details.AsReadOnly();
    private Authorization() { }

    private Authorization(
        Guid affiliateId,
        Guid providerId,
        IEnumerable<AuthorizationDetail> details)
    {
        var detailsList = details?.ToList() ?? new List<AuthorizationDetail>();
        if (affiliateId == Guid.Empty)
            throw new DomainException("AffiliateId no puede estar vacio ");
        if (providerId == Guid.Empty)
            throw new DomainException("ProviderId no puede estar vacio ");
        if (details == null || detailsList.Count == 0)
            throw new DomainException("DUna autorización debe tener al menos un detalle de autorización");

        Id = Guid.NewGuid();
        AffiliateId = affiliateId;
        ProviderId = providerId;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        _details = new List<AuthorizationDetail>();
        _details.AddRange(details);
    }

    public static Authorization Create(
        Guid affiliateId,
        Guid providerId,
        IEnumerable<AuthorizationDetail> details)
    {
        return new Authorization(affiliateId, providerId, details);
    }

    public void AddDetail(AuthorizationDetail detail)
    {
       ArgumentNullException.ThrowIfNull(detail);
        _details.Add(detail);
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
