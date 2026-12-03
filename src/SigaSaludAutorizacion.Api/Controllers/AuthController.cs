using SigaSaludAutorizacion.Application.Features.Authentication.Commands.Login;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SigaSaludAutorizacion.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(LoginResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            command,
            cancellationToken
        );

        Response.Headers.CacheControl = "no-store";

        return Ok(result);
    }

[HttpGet("me")]
[Authorize]
public IActionResult Me()
{
    return Ok(new
    {
        UserId = User.FindFirst("sub")?.Value,

        Roles = User.FindAll("role")
            .Select(x => x.Value),

        Permissions = User.FindAll("permission")
            .Select(x => x.Value)
    });
}

}