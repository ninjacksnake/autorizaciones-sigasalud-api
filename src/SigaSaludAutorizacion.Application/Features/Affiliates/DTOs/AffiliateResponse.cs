namespace SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;

public sealed record AffiliateResponse(
    Guid Id,
    Guid ContractingPartyId,
    Guid BrokerId,
    string FirstName,
    string LastName,
    string IdentificationNumber,
    bool IsActive);
