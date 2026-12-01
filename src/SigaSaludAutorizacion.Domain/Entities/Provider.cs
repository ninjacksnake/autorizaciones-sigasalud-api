using SigaSaludAutorizacion.Domain.Exceptions;
namespace SigaSaludAutorizacion.Domain.Entities;
public sealed class Provider
{
    public Guid Id { get; private set; }

    public Guid ProviderTypeId  { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string IdentificationNumber { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    private Provider() { }

    public Provider(Guid providerTypeId, string name, string identificationNumber)
    {
        if (providerTypeId == Guid.Empty)
            throw new DomainException("El Id del tipo de prestador no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del prestador no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(identificationNumber))
            throw new DomainException("El número de identificación tributaria del prestador no puede estar vacío.");

        Id = Guid.NewGuid();
        ProviderTypeId = providerTypeId;
        Name = name.Trim();
        IdentificationNumber = identificationNumber.Trim();
        IsActive = true;
    }
}