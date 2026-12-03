namespace SigaSaludAutorizacion.Domain.Policies;

/// <summary>
/// Resolves the cost-sharing distribution policy for a given affiliate and service type.
/// Allows evolving to plan-, affiliate-, or service-specific splits without changing domain entities.
/// </summary>
public interface ICostSharingPolicyProvider
{
    CostSharingPolicy GetPolicy(Guid affiliateId, Guid serviceTypeId);
}
