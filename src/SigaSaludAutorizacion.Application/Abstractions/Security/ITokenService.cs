namespace SigaSaludAutorizacion.Application.Abstractions.Security;

public interface ITokenService
{
    AccessToken GenerateAccessToken(TokenUser user);
}
    
