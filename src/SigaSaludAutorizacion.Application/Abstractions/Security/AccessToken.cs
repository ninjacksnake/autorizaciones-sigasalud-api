namespace SigaSaludAutorizacion.Application.Abstractions.Security;
public sealed record AccessToken
(
    string Token,
    DateTime Expiration
    
);