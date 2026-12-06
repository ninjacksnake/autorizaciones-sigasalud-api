using MediatR;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliateById;

public sealed record GetAffiliateByIdQuery(Guid Id) : IRequest<AffiliateResponse>;
