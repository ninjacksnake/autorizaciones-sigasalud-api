using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliates;

public sealed class GetAffiliatesQueryHandler
    : IRequestHandler<GetAffiliatesQuery, PagedResult<AffiliateResponse>>
{
    private readonly IAffiliateRepository _affiliateRepository;

    public GetAffiliatesQueryHandler(IAffiliateRepository affiliateRepository)
    {
        _affiliateRepository = affiliateRepository;
    }

    public Task<PagedResult<AffiliateResponse>> Handle(
        GetAffiliatesQuery request,
        CancellationToken cancellationToken)
    {
        return _affiliateRepository.GetPagedAsync(request, cancellationToken);
    }
}
