using MediatR;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.DeactivateAuthorization;

public sealed record DeactivateAuthorizationCommand(Guid Id) : IRequest;
