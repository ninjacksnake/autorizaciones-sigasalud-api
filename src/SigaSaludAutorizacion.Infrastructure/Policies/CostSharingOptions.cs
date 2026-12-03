namespace SigaSaludAutorizacion.Infrastructure.Policies;

public sealed class CostSharingOptions
{
    public const string SectionName = "CostSharing";

    public decimal ArsPercentage { get; set; } = 0.70m;
    public decimal AffiliatePercentage { get; set; } = 0.30m;
}
