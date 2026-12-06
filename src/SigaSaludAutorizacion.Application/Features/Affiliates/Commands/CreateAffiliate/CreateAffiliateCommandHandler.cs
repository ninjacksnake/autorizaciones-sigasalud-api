using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Features.Affiliates.Commands.Common;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;
using SigaSaludAutorizacion.Domain.Entities;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Commands.CreateAffiliate;

public sealed class CreateAffiliateCommandHandler
    : IRequestHandler<CreateAffiliateCommand, AffiliateResponse>
{
    private readonly IAffiliateRepository _affiliateRepository;

    public CreateAffiliateCommandHandler(IAffiliateRepository affiliateRepository)
    {
        _affiliateRepository = affiliateRepository;
    }

    public async Task<AffiliateResponse> Handle(
        CreateAffiliateCommand request,
        CancellationToken cancellationToken)
    {
        await AffiliateCommandSupport.ValidateReferencesAndUniquenessAsync(
            _affiliateRepository,
            request.ContractingPartyId,
            request.BrokerId,
            request.IdentificationNumber,
            excludeAffiliateId: null,
            cancellationToken);

        var affiliate = new Affiliate(
            request.ContractingPartyId,
            request.BrokerId,
            request.FirstName,
            request.LastName,
            request.IdentificationNumber);

        await _affiliateRepository.AddAsync(affiliate, cancellationToken);
        await _affiliateRepository.SaveChangesAsync(cancellationToken);

        return AffiliateCommandSupport.ToResponse(affiliate);
    }
}
