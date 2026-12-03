using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Catalogs.Queries.GetCatalogs;

public sealed class GetCatalogsQueryHandler
    : IRequestHandler<GetCatalogsQuery, CatalogsResponse>
{
    private readonly IAuthorizationReadRepository _readRepository;

    public GetCatalogsQueryHandler(IAuthorizationReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public Task<CatalogsResponse> Handle(
        GetCatalogsQuery request,
        CancellationToken cancellationToken)
    {
        return _readRepository.GetCatalogsAsync(cancellationToken);
    }
}
