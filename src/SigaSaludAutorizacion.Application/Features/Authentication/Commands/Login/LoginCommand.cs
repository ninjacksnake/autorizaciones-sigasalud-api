using MediatR;

namespace SigaSaludAutorizacion.Application.Features.Authentication.Commands.Login;

public sealed record LoginCommand
(
 string Email,
 string Password
) : IRequest<LoginResponse>
{
    public override string ToString() => "LoginCommand {Credentials =[REDACTED]}";
}