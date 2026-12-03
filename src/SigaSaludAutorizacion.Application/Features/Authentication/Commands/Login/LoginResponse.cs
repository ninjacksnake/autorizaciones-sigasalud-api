namespace SigaSaludAutorizacion.Application.Features.Authentication.Commands.Login;

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string TokenType = "Bearer"
);