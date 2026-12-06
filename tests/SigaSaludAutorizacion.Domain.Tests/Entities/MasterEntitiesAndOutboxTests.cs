using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Exceptions;

namespace SigaSaludAutorizacion.Domain.Tests.Entities;

public class MasterEntitiesAndOutboxTests
{
    [Fact]
    public void Broker_Constructor_ShouldAssignTrimmedIdentificationNumberAndCode()
    {
        var broker = new Broker(" BRK-1 ", " Corredores Unidos ", " 130999888 ");

        Assert.NotEqual(Guid.Empty, broker.Id);
        Assert.Equal("BRK-1", broker.Code);
        Assert.Equal("Corredores Unidos", broker.Name);
        Assert.Equal("130999888", broker.IdentificationNumber);
        Assert.True(broker.IsActive);
    }

    [Theory]
    [InlineData("", "Broker", "123")]
    [InlineData("BRK", "", "123")]
    [InlineData("BRK", "Broker", "")]
    public void Broker_Constructor_WithMissingFields_ShouldThrowDomainException(
        string code, string name, string identificationNumber)
    {
        Assert.Throws<DomainException>(() => new Broker(code, name, identificationNumber));
    }

    [Fact]
    public void ContractingParty_Constructor_ShouldAssignProperties()
    {
        var party = new ContractingParty(" CTR-1 ", " Empresa ABC ", " 101010101 ");

        Assert.NotEqual(Guid.Empty, party.Id);
        Assert.Equal("CTR-1", party.Code);
        Assert.Equal("Empresa ABC", party.Name);
        Assert.Equal("101010101", party.TaxIdentificationNumber);
        Assert.True(party.IsActive);
    }

    [Theory]
    [InlineData("", "Empresa", "101")]
    [InlineData("CTR", "", "101")]
    [InlineData("CTR", "Empresa", "")]
    public void ContractingParty_Constructor_WithMissingFields_ShouldThrowDomainException(
        string code, string name, string taxId)
    {
        Assert.Throws<DomainException>(() => new ContractingParty(code, name, taxId));
    }

    [Fact]
    public void Affiliate_Constructor_WithValidData_ShouldInitialize()
    {
        var contractingPartyId = Guid.NewGuid();
        var brokerId = Guid.NewGuid();

        var affiliate = new Affiliate(contractingPartyId, brokerId, " Juan ", " Pérez ", " 0011234 ");

        Assert.NotEqual(Guid.Empty, affiliate.Id);
        Assert.Equal(contractingPartyId, affiliate.ContractingPartyId);
        Assert.Equal(brokerId, affiliate.BrokerId);
        Assert.Equal("Juan", affiliate.FirstName);
        Assert.Equal("Pérez", affiliate.LastName);
        Assert.Equal("0011234", affiliate.IdentificationNumber);
        Assert.True(affiliate.IsActive);
    }

    [Fact]
    public void Affiliate_Constructor_WithEmptyBrokerId_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new Affiliate(Guid.NewGuid(), Guid.Empty, "Juan", "Pérez", "001"));
    }

    [Fact]
    public void Affiliate_Constructor_WithEmptyContractingPartyOrName_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new Affiliate(Guid.Empty, Guid.NewGuid(), "Juan", "Pérez", "001"));
        Assert.Throws<DomainException>(() =>
            new Affiliate(Guid.NewGuid(), Guid.NewGuid(), "", "Pérez", "001"));
        Assert.Throws<DomainException>(() =>
            new Affiliate(Guid.NewGuid(), Guid.NewGuid(), "Juan", "", "001"));
        Assert.Throws<DomainException>(() =>
            new Affiliate(Guid.NewGuid(), Guid.NewGuid(), "Juan", "Pérez", ""));
    }

    [Fact]
    public void Affiliate_Update_ShouldModifyFieldsAndValidate()
    {
        var affiliate = new Affiliate(Guid.NewGuid(), Guid.NewGuid(), "Juan", "Pérez", "001");
        var newPartyId = Guid.NewGuid();
        var newBrokerId = Guid.NewGuid();

        affiliate.Update(newPartyId, newBrokerId, " Carlos ", " Ruiz ", " 002 ", false);

        Assert.Equal(newPartyId, affiliate.ContractingPartyId);
        Assert.Equal(newBrokerId, affiliate.BrokerId);
        Assert.Equal("Carlos", affiliate.FirstName);
        Assert.Equal("Ruiz", affiliate.LastName);
        Assert.Equal("002", affiliate.IdentificationNumber);
        Assert.False(affiliate.IsActive);

        Assert.Throws<DomainException>(() =>
            affiliate.Update(Guid.Empty, newBrokerId, "Carlos", "Ruiz", "002", true));
    }

    [Fact]
    public void Provider_Constructor_ShouldValidateAndInitialize()
    {
        var typeId = Guid.NewGuid();
        var provider = new Provider(typeId, " Clínica Central ", " 101999111 ");

        Assert.NotEqual(Guid.Empty, provider.Id);
        Assert.Equal(typeId, provider.ProviderTypeId);
        Assert.Equal("Clínica Central", provider.Name);
        Assert.Equal("101999111", provider.IdentificationNumber);
        Assert.True(provider.IsActive);

        Assert.Throws<DomainException>(() => new Provider(Guid.Empty, "Name", "101"));
        Assert.Throws<DomainException>(() => new Provider(typeId, "", "101"));
        Assert.Throws<DomainException>(() => new Provider(typeId, "Name", ""));
    }

    [Fact]
    public void CatalogEntities_ShouldValidateAndSupportDeactivate()
    {
        var providerType = new ProviderType(" MED ", " Médico ");
        var serviceType = new ServiceType(" CON ", " Consulta ");

        Assert.Equal("MED", providerType.Code);
        Assert.Equal("Médico", providerType.Name);
        Assert.True(providerType.IsActive);

        providerType.Deactivate();
        Assert.False(providerType.IsActive);

        Assert.Equal("CON", serviceType.Code);
        Assert.Throws<DomainException>(() => new ProviderType("", "Médico"));
        Assert.Throws<DomainException>(() => new ServiceType("CON", ""));
    }

    [Fact]
    public void OutboxMessage_Lifecycle_ShouldTrackProcessedAndFailedStates()
    {
        var message = OutboxMessage.Create(" AuthorizationCreated ", "{\"id\":\"1\"}");

        Assert.NotEqual(Guid.Empty, message.Id);
        Assert.Equal("AuthorizationCreated", message.EventType);
        Assert.Null(message.ProcessedAtUtc);
        Assert.Equal(0, message.RetryCount);

        var longError = new string('x', 1500);
        message.MarkFailed(longError);
        Assert.Equal(1, message.RetryCount);
        Assert.Equal(1000, message.Error!.Length);

        var processedAt = DateTime.UtcNow;
        message.MarkProcessed(processedAt);
        Assert.Equal(processedAt, message.ProcessedAtUtc);
        Assert.Null(message.Error);

        Assert.Throws<DomainException>(() => OutboxMessage.Create("", "{}"));
        Assert.Throws<DomainException>(() => OutboxMessage.Create("Evt", ""));
    }
}
