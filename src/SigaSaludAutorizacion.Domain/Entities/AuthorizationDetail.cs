
using SigaSaludAutorizacion.Domain.Exceptions;
using SigaSaludAutorizacion.Domain.Policies;

namespace SigaSaludAutorizacion.Domain.Entities;
public sealed class AuthorizationDetail
{
    public Guid Id { get; private set; }
    public Guid ServiceTypeId { get; private set; }
    public decimal ClaimedAmount { get; private set; }
    public decimal ArsAmount { get; private set; }
    public decimal AffiliateAmount { get; private set; }

    private AuthorizationDetail()
    {
    }
 
    private AuthorizationDetail(
        Guid ServiceTypeId, 
        decimal ClaimedAmount, 
        CostSharingPolicy policy)
    {
       if (ServiceTypeId == Guid.Empty)
        throw new DomainException("ServiceTypeId no puede estar vacio ");
       if (ClaimedAmount < 0) // Validación de monto reclamado negativo menor a cero
        throw new DomainException("ClaimedAmount no puede ser menor o igual a cero");
       if(decimal.Round(ClaimedAmount, 2) != ClaimedAmount)
        throw new DomainException("ClaimedAmount debe tener como máximo 2 decimales");
        
        Id = Guid.NewGuid();
        this.ServiceTypeId = ServiceTypeId;
        this.ClaimedAmount = ClaimedAmount;

        this.ArsAmount = decimal.Round(
            ClaimedAmount * policy.ArsPercentage, 
            2, 
            MidpointRounding.AwayFromZero);

        this.AffiliateAmount = ClaimedAmount - this.ArsAmount;     
    }
    public static AuthorizationDetail Create(
        Guid ServiceTypeId, 
        decimal ClaimedAmount, 
        CostSharingPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return new AuthorizationDetail(ServiceTypeId, ClaimedAmount, policy);
    }
}