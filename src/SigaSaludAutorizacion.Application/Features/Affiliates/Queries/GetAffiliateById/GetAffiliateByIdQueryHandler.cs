using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Features.Affiliates.Commands.Common;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliateById;

public sealed class GetAffiliateByIdQueryHandler
    : IRequestHandler<GetAffiliateByIdQuery, AffiliateResponse>
{
    private readonly IAffiliateRepository _affiliateRepository;

    public GetAffiliateByIdQueryHandler(IAffiliateRepository affiliateRepository)
    {
        _affiliateRepository = affiliateRepository;
    }

    public async Task<AffiliateResponse> Handle(
        GetAffiliateByIdQuery request,
        CancellationToken cancellationToken)
    {
        var affiliate = await _affiliateRepository.GetByIdAsync(request.Id, cancellationToken);
        if (affiliate is null)
        {
            throw new NotFoundException($"El afiliado '{request.Id}' no existe.");
        }

        return AffiliateCommandSupport.ToResponse(affiliate);
    }
}
