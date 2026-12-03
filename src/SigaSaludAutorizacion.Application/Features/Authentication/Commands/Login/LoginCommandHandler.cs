using SigaSaludAutorizacion.Application.Abstractions.Security;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using MediatR;

namespace SigaSaludAutorizacion.Application.Features
    .Authentication.Commands.Login;

public sealed class LoginCommandHandler
    : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(
        IIdentityService identityService,
        ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _identityService.AuthenticateAsync(
            request.Email,
            request.Password,
            cancellationToken
        );

        if (user is null)
        {
            throw new InvalidCredentialException();
        }

        var token = _tokenService.GenerateAccessToken(user);

        return new LoginResponse(
            token.Token,
            token.Expiration
        );
    }
}