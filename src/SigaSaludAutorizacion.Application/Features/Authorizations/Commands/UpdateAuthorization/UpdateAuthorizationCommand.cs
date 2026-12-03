using MediatR;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.UpdateAuthorization;

public sealed record UpdateAuthorizationCommand(
    Guid Id,
    Guid AffiliateId,
    Guid ProviderId,
    IReadOnlyList<AuthorizationDetailItemRequest> Details,
    string? RowVersion = null) : IRequest<AuthorizationDetailResponse>;
