using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Features.Affiliates.Commands.Common;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Commands.UpdateAffiliate;

public sealed class UpdateAffiliateCommandHandler
    : IRequestHandler<UpdateAffiliateCommand, AffiliateResponse>
{
    private readonly IAffiliateRepository _affiliateRepository;

    public UpdateAffiliateCommandHandler(IAffiliateRepository affiliateRepository)
    {
        _affiliateRepository = affiliateRepository;
    }

    public async Task<AffiliateResponse> Handle(
        UpdateAffiliateCommand request,
        CancellationToken cancellationToken)
    {
        var affiliate = await _affiliateRepository.GetByIdAsync(request.Id, cancellationToken);
        if (affiliate is null)
        {
            throw new NotFoundException($"El afiliado '{request.Id}' no existe.");
        }

        await AffiliateCommandSupport.ValidateReferencesAndUniquenessAsync(
            _affiliateRepository,
            request.ContractingPartyId,
            request.BrokerId,
            request.IdentificationNumber,
            excludeAffiliateId: request.Id,
            cancellationToken);

        affiliate.Update(
            request.ContractingPartyId,
            request.BrokerId,
            request.FirstName,
            request.LastName,
            request.IdentificationNumber,
            request.IsActive);

        await _affiliateRepository.SaveChangesAsync(cancellationToken);

        return AffiliateCommandSupport.ToResponse(affiliate);
    }
}
