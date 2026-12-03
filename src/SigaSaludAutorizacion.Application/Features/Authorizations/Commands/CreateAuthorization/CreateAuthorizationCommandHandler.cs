using System.Text.Json;
using Mapster;
using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.Common;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Policies;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.CreateAuthorization;

public sealed class CreateAuthorizationCommandHandler
    : IRequestHandler<CreateAuthorizationCommand, AuthorizationDetailResponse>
{
    private readonly IAuthorizationWriteRepository _writeRepository;
    private readonly IAuthorizationReadRepository _readRepository;
    private readonly ICostSharingPolicyProvider _policyProvider;
    private readonly TypeAdapterConfig _mapperConfig;

    public CreateAuthorizationCommandHandler(
        IAuthorizationWriteRepository writeRepository,
        IAuthorizationReadRepository readRepository,
        ICostSharingPolicyProvider policyProvider,
        TypeAdapterConfig mapperConfig)
    {
        _writeRepository = writeRepository;
        _readRepository = readRepository;
        _policyProvider = policyProvider;
        _mapperConfig = mapperConfig;
    }

    public async Task<AuthorizationDetailResponse> Handle(
        CreateAuthorizationCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedKey = string.IsNullOrWhiteSpace(request.IdempotencyKey)
            ? null
            : request.IdempotencyKey.Trim();

        if (normalizedKey is not null)
        {
            var existing = await _writeRepository.GetByIdempotencyKeyAsync(
                normalizedKey,
                cancellationToken);

            if (existing is not null)
            {
                return await AuthorizationCommandSupport.MapSavedResponseAsync(
                    _readRepository,
                    _mapperConfig,
                    existing,
                    cancellationToken);
            }
        }

        await AuthorizationCommandSupport.ValidateReferencedEntitiesAsync(
            _writeRepository,
            request.AffiliateId,
            request.ProviderId,
            request.Details,
            cancellationToken);

        var details = AuthorizationCommandSupport.BuildDetails(
            request.AffiliateId,
            request.Details,
            _policyProvider);

        var authorization = Authorization.Create(
            request.AffiliateId,
            request.ProviderId,
            details,
            normalizedKey);

        var payload = JsonSerializer.Serialize(new
        {
            authorization.Id,
            authorization.AffiliateId,
            authorization.ProviderId,
            authorization.IsActive,
            authorization.CreatedAt,
            TotalClaimedAmount = authorization.Details.Sum(d => d.ClaimedAmount),
            TotalArsAmount = authorization.Details.Sum(d => d.ArsAmount),
            TotalAffiliateAmount = authorization.Details.Sum(d => d.AffiliateAmount)
        });

        await _writeRepository.AddAsync(authorization, cancellationToken);
        await _writeRepository.AddOutboxMessageAsync(
            OutboxMessage.Create("AuthorizationCreated", payload),
            cancellationToken);
        await _writeRepository.SaveChangesAsync(cancellationToken);

        return await AuthorizationCommandSupport.MapSavedResponseAsync(
            _readRepository,
            _mapperConfig,
            authorization,
            cancellationToken);
    }
}
