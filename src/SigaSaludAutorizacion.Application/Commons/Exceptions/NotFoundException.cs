namespace SigaSaludAutorizacion.Application.Commons.Exceptions;

public sealed class NotFoundException(string message) : Exception(message);
