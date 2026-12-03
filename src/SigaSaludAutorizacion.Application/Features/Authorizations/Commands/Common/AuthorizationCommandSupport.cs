using FluentValidation;
using Mapster;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Policies;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.Common;

internal sealed class AuthorizationDetailItemValidator : AbstractValidator<AuthorizationDetailItemRequest>
{
    public AuthorizationDetailItemValidator()
    {
        RuleFor(x => x.ServiceTypeId)
            .NotEmpty()
            .WithMessage("ServiceTypeId es requerido.");

        RuleFor(x => x.ClaimedAmount)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("ClaimedAmount no puede ser negativo.")
            .Must(amount => decimal.Round(amount, 2) == amount)
            .WithMessage("ClaimedAmount debe tener como máximo 2 decimales.");
    }
}

internal static class AuthorizationCommandSupport
{
    public static async Task ValidateReferencedEntitiesAsync(
        IAuthorizationWriteRepository writeRepository,
        Guid affiliateId,
        Guid providerId,
        IReadOnlyCollection<AuthorizationDetailItemRequest> items,
        CancellationToken cancellationToken)
    {
        if (!await writeRepository.AffiliateExistsAndIsActiveAsync(affiliateId, cancellationToken))
        {
            throw new NotFoundException($"El afiliado '{affiliateId}' no existe o está inactivo.");
        }

        if (!await writeRepository.ProviderExistsAndIsActiveAsync(providerId, cancellationToken))
        {
            throw new NotFoundException($"El prestador '{providerId}' no existe o está inactivo.");
        }

        var distinctServiceTypeIds = items
            .Select(x => x.ServiceTypeId)
            .Distinct()
            .ToArray();

        var existingServiceTypes = await writeRepository.GetExistingActiveServiceTypeIdsAsync(
            distinctServiceTypeIds,
            cancellationToken);

        var missing = distinctServiceTypeIds
            .Where(id => !existingServiceTypes.Contains(id))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new NotFoundException(
                $"Uno o más tipos de servicio no existen o están inactivos: {string.Join(", ", missing)}.");
        }
    }

    public static List<AuthorizationDetail> BuildDetails(
        Guid affiliateId,
        IReadOnlyCollection<AuthorizationDetailItemRequest> items,
        ICostSharingPolicyProvider policyProvider)
    {
        return items
            .Select(item =>
            {
                var policy = policyProvider.GetPolicy(affiliateId, item.ServiceTypeId);
                return AuthorizationDetail.Create(item.ServiceTypeId, item.ClaimedAmount, policy);
            })
            .ToList();
    }

    public static async Task<AuthorizationDetailResponse> MapSavedResponseAsync(
        IAuthorizationReadRepository readRepository,
        TypeAdapterConfig mapperConfig,
        Authorization authorization,
        CancellationToken cancellationToken)
    {
        var projected = await readRepository.GetByIdAsync(authorization.Id, cancellationToken);
        return projected ?? authorization.Adapt<AuthorizationDetailResponse>(mapperConfig);
    }
}
