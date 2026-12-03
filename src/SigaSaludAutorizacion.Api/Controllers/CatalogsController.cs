using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Application.Features.Catalogs.Queries.GetCatalogs;

namespace SigaSaludAutorizacion.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/catalogs")]
public sealed class CatalogsController : ControllerBase
{
    private readonly ISender _sender;

    public CatalogsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CatalogsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogsResponse>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCatalogsQuery(), cancellationToken);
        return Ok(result);
    }
}
