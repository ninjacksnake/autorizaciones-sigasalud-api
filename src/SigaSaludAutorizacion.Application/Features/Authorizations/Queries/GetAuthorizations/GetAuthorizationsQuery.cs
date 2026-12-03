using MediatR;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizations;

public sealed record GetAuthorizationsQuery(
    Guid? AffiliateId = null,
    Guid? ProviderId = null,
    Guid? ServiceTypeId = null,
    bool? IsActive = null,
    DateTime? FromDateUtc = null,
    DateTime? ToDateUtc = null,
    string? Search = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<AuthorizationSummaryDto>>;
