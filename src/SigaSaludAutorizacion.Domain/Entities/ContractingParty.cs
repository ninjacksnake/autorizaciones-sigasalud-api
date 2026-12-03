using SigaSaludAutorizacion.Domain.Exceptions;

namespace SigaSaludAutorizacion.Domain.Entities;
public sealed class ContractingParty 
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;   
    public string TaxIdentificationNumber { get; private set; } = string.Empty; 
    public bool IsActive { get; private set; }
    private ContractingParty() { }

    public ContractingParty(string code, string name, string taxIdentificationNumber)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("El código del contratante no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del contratante no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(taxIdentificationNumber))
            throw new DomainException("El número de identificación tributaria del contratante no puede estar vacío.");

        Id = Guid.NewGuid();
        Code = code.Trim();
        Name = name.Trim();
        TaxIdentificationNumber = taxIdentificationNumber.Trim();
        IsActive = true;
    }
}