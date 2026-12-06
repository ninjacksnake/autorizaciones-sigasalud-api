using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;
using SigaSaludAutorizacion.Domain.Entities;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Commands.Common;

internal static class AffiliateCommandSupport
{
    public static async Task ValidateReferencesAndUniquenessAsync(
        IAffiliateRepository repository,
        Guid contractingPartyId,
        Guid brokerId,
        string identificationNumber,
        Guid? excludeAffiliateId,
        CancellationToken cancellationToken)
    {
        if (!await repository.ContractingPartyExistsAndIsActiveAsync(contractingPartyId, cancellationToken))
        {
            throw new NotFoundException($"El contratante '{contractingPartyId}' no existe o está inactivo.");
        }

        if (!await repository.BrokerExistsAndIsActiveAsync(brokerId, cancellationToken))
        {
            throw new NotFoundException($"El intermediario '{brokerId}' no existe o está inactivo.");
        }

        var normalizedId = identificationNumber.Trim();
        if (await repository.IdentificationNumberExistsAsync(normalizedId, excludeAffiliateId, cancellationToken))
        {
            throw new ConflictException($"Ya existe un afiliado con el número de identificación '{normalizedId}'.");
        }
    }

    public static AffiliateResponse ToResponse(Affiliate affiliate) => new(
        affiliate.Id,
        affiliate.ContractingPartyId,
        affiliate.BrokerId,
        affiliate.FirstName,
        affiliate.LastName,
        affiliate.IdentificationNumber,
        affiliate.IsActive);
}
