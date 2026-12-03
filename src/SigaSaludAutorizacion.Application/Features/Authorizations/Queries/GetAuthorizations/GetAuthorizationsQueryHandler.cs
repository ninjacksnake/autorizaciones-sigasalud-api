using MediatR;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizations;

public sealed class GetAuthorizationsQueryHandler
    : IRequestHandler<GetAuthorizationsQuery, PagedResult<AuthorizationSummaryDto>>
{
    private readonly IAuthorizationReadRepository _readRepository;

    public GetAuthorizationsQueryHandler(IAuthorizationReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public Task<PagedResult<AuthorizationSummaryDto>> Handle(
        GetAuthorizationsQuery request,
        CancellationToken cancellationToken)
    {
        return _readRepository.GetPagedAsync(request, cancellationToken);
    }
}
