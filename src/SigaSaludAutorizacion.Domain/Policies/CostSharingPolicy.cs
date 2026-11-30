using SigaSaludAutorizacion.Domain.Exceptions;
namespace SigaSaludAutorizacion.Domain.Policies;
public class CostSharingPolicy
{
    public decimal ArsPercentage { get; }
    public decimal AffiliatePercentage { get;  }
    public CostSharingPolicy(decimal arsPercentage, decimal affiliatePercentage)
    {
        if (arsPercentage < 0 || affiliatePercentage < 0)
            throw new DomainException("ArsPercentage y AffiliatePercentage no pueden ser negativos");   
        if (arsPercentage < 0 || arsPercentage > 70)
            throw new DomainException("ArsPercentage debe estar entre 0 y 70");
        if (affiliatePercentage < 0 || affiliatePercentage > 30)
            throw new DomainException("AffiliatePercentage debe estar entre 0 y 30");
        if (arsPercentage + affiliatePercentage != 1m)
            throw new DomainException("La suma de ArsPercentage y AffiliatePercentage debe ser igual a 100%");
      
        ArsPercentage = arsPercentage;
        AffiliatePercentage = affiliatePercentage;

    }

    // usamos m para indicar que es un decimal
    public static CostSharingPolicy Standard => new CostSharingPolicy(0.70m, 0.30m);
}