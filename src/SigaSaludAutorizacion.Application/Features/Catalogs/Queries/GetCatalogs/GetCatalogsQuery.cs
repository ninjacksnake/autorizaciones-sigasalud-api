using MediatR;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

namespace SigaSaludAutorizacion.Application.Features.Catalogs.Queries.GetCatalogs;

public sealed record GetCatalogsQuery() : IRequest<CatalogsResponse>;
