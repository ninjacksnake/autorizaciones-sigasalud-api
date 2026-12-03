namespace SigaSaludAutorizacion.Application.Abstractions.Security;

public interface IIdentityService
{
  Task<TokenUser?> AuthenticateAsync(
    string email,
    string password,
    CancellationToken cancellationToken = default
  );

}