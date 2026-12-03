namespace SigaSaludAutorizacion.Application.Commons.Exceptions;

public sealed class ConflictException(string message) : Exception(message);
