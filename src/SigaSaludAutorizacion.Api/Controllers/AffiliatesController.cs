using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Affiliates.Commands.CreateAffiliate;
using SigaSaludAutorizacion.Application.Features.Affiliates.Commands.UpdateAffiliate;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;
using SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliateById;
using SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliates;

namespace SigaSaludAutorizacion.Api.Controllers;

public sealed record CreateAffiliateRequest(
    Guid ContractingPartyId,
    Guid BrokerId,
    string FirstName,
    string LastName,
    string IdentificationNumber);

public sealed record UpdateAffiliateRequest(
    Guid ContractingPartyId,
    Guid BrokerId,
    string FirstName,
    string LastName,
    string IdentificationNumber,
    bool IsActive = true);

[ApiController]
[Authorize]
[Route("api/affiliates")]
public sealed class AffiliatesController : ControllerBase
{
    private readonly ISender _sender;

    public AffiliatesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(typeof(AffiliateResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AffiliateResponse>> Create(
        [FromBody] CreateAffiliateRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateAffiliateCommand(
            request.ContractingPartyId,
            request.BrokerId,
            request.FirstName,
            request.LastName,
            request.IdentificationNumber);

        var result = await _sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AffiliateResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<AffiliateResponse>>> GetAll(
        [FromQuery] Guid? contractingPartyId,
        [FromQuery] Guid? brokerId,
        [FromQuery] bool? isActive,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAffiliatesQuery(
            contractingPartyId,
            brokerId,
            isActive,
            search,
            page,
            pageSize);

        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AffiliateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AffiliateResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAffiliateByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AffiliateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AffiliateResponse>> Update(
        Guid id,
        [FromBody] UpdateAffiliateRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateAffiliateCommand(
            id,
            request.ContractingPartyId,
            request.BrokerId,
            request.FirstName,
            request.LastName,
            request.IdentificationNumber,
            request.IsActive);

        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }
}
