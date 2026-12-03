using SigaSaludAutorizacion.Domain.Exceptions;
namespace SigaSaludAutorizacion.Domain.Entities;

public sealed class Affiliate
{
    public Guid Id { get; private set; }
    public Guid ContractingPartyId { get; private set; }
    public Guid BrokerId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string IdentificationNumber { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    private Affiliate() { }
    public Affiliate(
        Guid contractingPartyId, 
        Guid brokerId, 
        string firstName, 
        string lastName, 
        string identificationNumber)
    {
        if (contractingPartyId == Guid.Empty)
            throw new DomainException("El Id del contratante no puede estar vacío.");
        if (brokerId == Guid.Empty)
            throw new DomainException("El Id del intermediario no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("El nombre del afiliado no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("El apellido del afiliado no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(identificationNumber))
            throw new DomainException("El número de identificación del afiliado no puede estar vacío.");

        Id = Guid.NewGuid();
        ContractingPartyId = contractingPartyId;
        BrokerId = brokerId;
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        IdentificationNumber = identificationNumber.Trim();
        IsActive = true;
    }
}