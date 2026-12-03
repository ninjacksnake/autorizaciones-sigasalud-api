using MediatR;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizationById;

public sealed record GetAuthorizationByIdQuery(Guid Id) : IRequest<AuthorizationDetailResponse>;
