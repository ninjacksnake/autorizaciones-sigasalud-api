using Mapster;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Domain.Entities;

namespace SigaSaludAutorizacion.Application.Mapping;

public static class AuthorizationMappingConfig
{
    public static void Register(TypeAdapterConfig config)
    {
        config.NewConfig<AuthorizationDetail, AuthorizationDetailItemDto>()
            .Map(dest => dest.ServiceTypeCode, _ => string.Empty)
            .Map(dest => dest.ServiceTypeName, _ => string.Empty);

        config.NewConfig<Authorization, AuthorizationDetailResponse>()
            .Map(dest => dest.AffiliateFullName, _ => string.Empty)
            .Map(dest => dest.AffiliateIdentification, _ => string.Empty)
            .Map(dest => dest.ProviderName, _ => string.Empty)
            .Map(dest => dest.ProviderTypeName, _ => string.Empty)
            .Map(dest => dest.RowVersion, _ => (string?)null)
            .Map(dest => dest.TotalClaimedAmount, src => src.Details.Sum(d => d.ClaimedAmount))
            .Map(dest => dest.TotalArsAmount, src => src.Details.Sum(d => d.ArsAmount))
            .Map(dest => dest.TotalAffiliateAmount, src => src.Details.Sum(d => d.AffiliateAmount))
            .Map(dest => dest.Details, src => src.Details.Adapt<IReadOnlyList<AuthorizationDetailItemDto>>(config));
    }
}
