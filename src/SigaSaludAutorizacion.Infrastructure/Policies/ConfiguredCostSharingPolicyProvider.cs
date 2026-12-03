using Microsoft.Extensions.Options;
using SigaSaludAutorizacion.Domain.Policies;

namespace SigaSaludAutorizacion.Infrastructure.Policies;

public sealed class ConfiguredCostSharingPolicyProvider : ICostSharingPolicyProvider
{
    private readonly CostSharingOptions _options;

    public ConfiguredCostSharingPolicyProvider(IOptions<CostSharingOptions> options)
    {
        _options = options.Value;
    }

    public CostSharingPolicy GetPolicy(Guid affiliateId, Guid serviceTypeId)
    {
        return new CostSharingPolicy(_options.ArsPercentage, _options.AffiliatePercentage);
    }
}
