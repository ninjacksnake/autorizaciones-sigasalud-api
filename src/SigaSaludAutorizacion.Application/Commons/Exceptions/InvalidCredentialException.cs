namespace SigaSaludAutorizacion.Application.Commons.Exceptions;

public sealed class InvalidCredentialException : Exception
{
    public InvalidCredentialException() : base("Credenciales invalidas") { }
  
}