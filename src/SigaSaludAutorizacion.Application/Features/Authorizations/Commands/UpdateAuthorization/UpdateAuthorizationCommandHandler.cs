using System.Text.Json;
using Mapster;
using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.Common;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Policies;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.UpdateAuthorization;

public sealed class UpdateAuthorizationCommandHandler
    : IRequestHandler<UpdateAuthorizationCommand, AuthorizationDetailResponse>
{
    private readonly IAuthorizationWriteRepository _writeRepository;
    private readonly IAuthorizationReadRepository _readRepository;
    private readonly ICostSharingPolicyProvider _policyProvider;
    private readonly TypeAdapterConfig _mapperConfig;

    public UpdateAuthorizationCommandHandler(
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
        UpdateAuthorizationCommand request,
        CancellationToken cancellationToken)
    {
        var authorization = await _writeRepository.GetByIdWithDetailsAsync(
            request.Id,
            cancellationToken);

        if (authorization is null)
        {
            throw new NotFoundException($"La autorización '{request.Id}' no existe.");
        }

        if (!string.IsNullOrWhiteSpace(request.RowVersion))
        {
            var rowVersionBytes = Convert.FromBase64String(request.RowVersion);
            _writeRepository.SetOriginalRowVersion(authorization, rowVersionBytes);
        }

        await AuthorizationCommandSupport.ValidateReferencedEntitiesAsync(
            _writeRepository,
            request.AffiliateId,
            request.ProviderId,
            request.Details,
            cancellationToken);

        var previousDetails = authorization.Details.ToList();
        var newDetails = AuthorizationCommandSupport.BuildDetails(
            request.AffiliateId,
            request.Details,
            _policyProvider);

        authorization.Update(request.AffiliateId, request.ProviderId, newDetails);
        _writeRepository.ReplaceDetails(authorization, previousDetails, newDetails);

        var payload = JsonSerializer.Serialize(new
        {
            authorization.Id,
            authorization.AffiliateId,
            authorization.ProviderId,
            authorization.IsActive,
            authorization.UpdatedAt,
            TotalClaimedAmount = authorization.Details.Sum(d => d.ClaimedAmount),
            TotalArsAmount = authorization.Details.Sum(d => d.ArsAmount),
            TotalAffiliateAmount = authorization.Details.Sum(d => d.AffiliateAmount)
        });

        await _writeRepository.AddOutboxMessageAsync(
            OutboxMessage.Create("AuthorizationUpdated", payload),
            cancellationToken);
        await _writeRepository.SaveChangesAsync(cancellationToken);

        return await AuthorizationCommandSupport.MapSavedResponseAsync(
            _readRepository,
            _mapperConfig,
            authorization,
            cancellationToken);
    }
}
