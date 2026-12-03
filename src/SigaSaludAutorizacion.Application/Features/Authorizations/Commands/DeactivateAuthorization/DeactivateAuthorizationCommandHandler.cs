using System.Text.Json;
using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Domain.Entities;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Commands.DeactivateAuthorization;

public sealed class DeactivateAuthorizationCommandHandler : IRequestHandler<DeactivateAuthorizationCommand>
{
    private readonly IAuthorizationWriteRepository _writeRepository;

    public DeactivateAuthorizationCommandHandler(IAuthorizationWriteRepository writeRepository)
    {
        _writeRepository = writeRepository;
    }

    public async Task Handle(
        DeactivateAuthorizationCommand request,
        CancellationToken cancellationToken)
    {
        var authorization = await _writeRepository.GetByIdWithDetailsAsync(
            request.Id,
            cancellationToken);

        if (authorization is null)
        {
            throw new NotFoundException($"La autorización '{request.Id}' no existe.");
        }

        if (!authorization.IsActive)
        {
            return;
        }

        authorization.Deactivate();

        var payload = JsonSerializer.Serialize(new
        {
            authorization.Id,
            authorization.IsActive,
            authorization.UpdatedAt
        });

        await _writeRepository.AddOutboxMessageAsync(
            OutboxMessage.Create("AuthorizationDeactivated", payload),
            cancellationToken);
        await _writeRepository.SaveChangesAsync(cancellationToken);
    }
}
