using SigaSaludAutorizacion.Domain.Exceptions;

namespace SigaSaludAutorizacion.Domain.Entities;
public sealed class Broker 
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;   
    public string IdentificationNumber { get; private set; } = string.Empty; 
    public bool IsActive { get; private set; }
    private Broker() { }

    public Broker(string code, string name, string identificationNumber)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("El código del corredor no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del corredor no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(identificationNumber))
            throw new DomainException("El número de identificación tributaria del corredor no puede estar vacío.");

        Id = Guid.NewGuid();
        Code = code.Trim();
        Name = name.Trim();
        IdentificationNumber = identificationNumber.Trim();
        IsActive = true;
    }
}