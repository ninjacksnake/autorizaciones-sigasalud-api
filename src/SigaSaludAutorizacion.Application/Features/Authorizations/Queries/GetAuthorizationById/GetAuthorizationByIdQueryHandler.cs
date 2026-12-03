using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizationById;

public sealed class GetAuthorizationByIdQueryHandler
    : IRequestHandler<GetAuthorizationByIdQuery, AuthorizationDetailResponse>
{
    private readonly IAuthorizationReadRepository _readRepository;

    public GetAuthorizationByIdQueryHandler(IAuthorizationReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<AuthorizationDetailResponse> Handle(
        GetAuthorizationByIdQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _readRepository.GetByIdAsync(request.Id, cancellationToken);

        return result
            ?? throw new NotFoundException($"La autorización '{request.Id}' no existe.");
    }
}
