using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizations;

namespace SigaSaludAutorizacion.Application.Abstractions.Persistence;

public interface IAuthorizationReadRepository
{
    Task<PagedResult<AuthorizationSummaryDto>> GetPagedAsync(
        GetAuthorizationsQuery query,
        CancellationToken cancellationToken = default);

    Task<AuthorizationDetailResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<CatalogsResponse> GetCatalogsAsync(
        CancellationToken cancellationToken = default);
}
