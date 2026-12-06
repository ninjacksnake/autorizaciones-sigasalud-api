using MediatR;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliates;

public sealed record GetAffiliatesQuery(
    Guid? ContractingPartyId = null,
    Guid? BrokerId = null,
    bool? IsActive = null,
    string? Search = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<AffiliateResponse>>;
