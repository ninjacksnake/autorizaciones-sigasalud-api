using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.CreateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.DeactivateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.UpdateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizationById;
using SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizations;

namespace SigaSaludAutorizacion.Api.Controllers;

public sealed record CreateAuthorizationRequest(
    Guid AffiliateId,
    Guid ProviderId,
    IReadOnlyList<AuthorizationDetailItemRequest> Details);

public sealed record UpdateAuthorizationRequest(
    Guid AffiliateId,
    Guid ProviderId,
    IReadOnlyList<AuthorizationDetailItemRequest> Details,
    string? RowVersion = null);

[ApiController]
[Authorize]
[Route("api/authorizations")]
public sealed class AuthorizationsController : ControllerBase
{
    private readonly ISender _sender;

    public AuthorizationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(typeof(AuthorizationDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AuthorizationDetailResponse>> Create(
        [FromBody] CreateAuthorizationRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var command = new CreateAuthorizationCommand(
            request.AffiliateId,
            request.ProviderId,
            request.Details,
            idempotencyKey);

        var result = await _sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AuthorizationDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AuthorizationDetailResponse>> Update(
        Guid id,
        [FromBody] UpdateAuthorizationRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateAuthorizationCommand(
            id,
            request.AffiliateId,
            request.ProviderId,
            request.Details,
            request.RowVersion);

        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AuthorizationSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<AuthorizationSummaryDto>>> GetAll(
        [FromQuery] Guid? affiliateId,
        [FromQuery] Guid? providerId,
        [FromQuery] Guid? serviceTypeId,
        [FromQuery] bool? isActive,
        [FromQuery] DateTime? fromDateUtc,
        [FromQuery] DateTime? toDateUtc,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAuthorizationsQuery(
            affiliateId,
            providerId,
            serviceTypeId,
            isActive,
            fromDateUtc,
            toDateUtc,
            search,
            page,
            pageSize);

        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AuthorizationDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuthorizationDetailResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAuthorizationByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeactivateAuthorizationCommand(id), cancellationToken);
        return NoContent();
    }
}
