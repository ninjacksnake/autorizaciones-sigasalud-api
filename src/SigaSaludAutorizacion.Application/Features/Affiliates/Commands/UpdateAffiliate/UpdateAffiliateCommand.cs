using MediatR;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Commands.UpdateAffiliate;

public sealed record UpdateAffiliateCommand(
    Guid Id,
    Guid ContractingPartyId,
    Guid BrokerId,
    string FirstName,
    string LastName,
    string IdentificationNumber,
    bool IsActive = true) : IRequest<AffiliateResponse>;
