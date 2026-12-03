using MediatR;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.CreateAuthorization;

public sealed record CreateAuthorizationCommand(
    Guid AffiliateId,
    Guid ProviderId,
    IReadOnlyList<AuthorizationDetailItemRequest> Details,
    string? IdempotencyKey = null) : IRequest<AuthorizationDetailResponse>;
