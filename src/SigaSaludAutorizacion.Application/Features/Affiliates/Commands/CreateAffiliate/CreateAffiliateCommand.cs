using MediatR;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Commands.CreateAffiliate;

public sealed record CreateAffiliateCommand(
    Guid ContractingPartyId,
    Guid BrokerId,
    string FirstName,
    string LastName,
    string IdentificationNumber) : IRequest<AffiliateResponse>;
