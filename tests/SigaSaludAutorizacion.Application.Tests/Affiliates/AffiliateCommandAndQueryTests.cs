using NSubstitute;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Affiliates.Commands.CreateAffiliate;
using SigaSaludAutorizacion.Application.Features.Affiliates.Commands.UpdateAffiliate;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;
using SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliateById;
using SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliates;
using SigaSaludAutorizacion.Domain.Entities;

namespace SigaSaludAutorizacion.Application.Tests.Affiliates;

public class AffiliateCommandAndQueryTests
{
    private readonly IAffiliateRepository _repository = Substitute.For<IAffiliateRepository>();

    [Fact]
    public async Task Create_ValidCommand_ShouldPersistAndReturnResponse()
    {
        var partyId = Guid.NewGuid();
        var brokerId = Guid.NewGuid();

        _repository.ContractingPartyExistsAndIsActiveAsync(partyId, Arg.Any<CancellationToken>()).Returns(true);
        _repository.BrokerExistsAndIsActiveAsync(brokerId, Arg.Any<CancellationToken>()).Returns(true);
        _repository.IdentificationNumberExistsAsync("00112345678", null, Arg.Any<CancellationToken>()).Returns(false);

        var handler = new CreateAffiliateCommandHandler(_repository);
        var result = await handler.Handle(
            new CreateAffiliateCommand(partyId, brokerId, " Laura ", " Martínez ", " 00112345678 "),
            CancellationToken.None);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Laura", result.FirstName);
        Assert.Equal("Martínez", result.LastName);
        Assert.Equal("00112345678", result.IdentificationNumber);
        Assert.True(result.IsActive);

        await _repository.Received(1).AddAsync(Arg.Any<Affiliate>(), Arg.Any<CancellationToken>());
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_MissingContractingPartyOrBroker_ShouldThrowNotFoundException()
    {
        var partyId = Guid.NewGuid();
        var brokerId = Guid.NewGuid();
        var handler = new CreateAffiliateCommandHandler(_repository);

        _repository.ContractingPartyExistsAndIsActiveAsync(partyId, Arg.Any<CancellationToken>()).Returns(false);
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new CreateAffiliateCommand(partyId, brokerId, "Ana", "Gómez", "001"),
            CancellationToken.None));

        _repository.ContractingPartyExistsAndIsActiveAsync(partyId, Arg.Any<CancellationToken>()).Returns(true);
        _repository.BrokerExistsAndIsActiveAsync(brokerId, Arg.Any<CancellationToken>()).Returns(false);
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new CreateAffiliateCommand(partyId, brokerId, "Ana", "Gómez", "001"),
            CancellationToken.None));
    }

    [Fact]
    public async Task Create_DuplicateIdentificationNumber_ShouldThrowConflictException()
    {
        var partyId = Guid.NewGuid();
        var brokerId = Guid.NewGuid();
        _repository.ContractingPartyExistsAndIsActiveAsync(partyId, Arg.Any<CancellationToken>()).Returns(true);
        _repository.BrokerExistsAndIsActiveAsync(brokerId, Arg.Any<CancellationToken>()).Returns(true);
        _repository.IdentificationNumberExistsAsync("00112345678", null, Arg.Any<CancellationToken>()).Returns(true);

        var handler = new CreateAffiliateCommandHandler(_repository);

        await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(
            new CreateAffiliateCommand(partyId, brokerId, "Ana", "Gómez", "00112345678"),
            CancellationToken.None));
    }

    [Fact]
    public async Task Update_ValidCommand_ShouldModifyAffiliateAndSave()
    {
        var partyId = Guid.NewGuid();
        var brokerId = Guid.NewGuid();
        var existing = new Affiliate(Guid.NewGuid(), Guid.NewGuid(), "Old", "Name", "001");

        _repository.GetByIdAsync(existing.Id, Arg.Any<CancellationToken>()).Returns(existing);
        _repository.ContractingPartyExistsAndIsActiveAsync(partyId, Arg.Any<CancellationToken>()).Returns(true);
        _repository.BrokerExistsAndIsActiveAsync(brokerId, Arg.Any<CancellationToken>()).Returns(true);
        _repository.IdentificationNumberExistsAsync("002", existing.Id, Arg.Any<CancellationToken>()).Returns(false);

        var handler = new UpdateAffiliateCommandHandler(_repository);
        var result = await handler.Handle(
            new UpdateAffiliateCommand(existing.Id, partyId, brokerId, " New ", " Name ", " 002 ", false),
            CancellationToken.None);

        Assert.Equal(partyId, result.ContractingPartyId);
        Assert.Equal(brokerId, result.BrokerId);
        Assert.Equal("New", result.FirstName);
        Assert.Equal("002", result.IdentificationNumber);
        Assert.False(result.IsActive);

        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_MissingAffiliateOrDuplicateId_ShouldThrowExpectedException()
    {
        var handler = new UpdateAffiliateCommandHandler(_repository);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new UpdateAffiliateCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Ana", "Gómez", "001"),
            CancellationToken.None));

        var partyId = Guid.NewGuid();
        var brokerId = Guid.NewGuid();
        var existing = new Affiliate(partyId, brokerId, "Ana", "Gómez", "001");
        _repository.GetByIdAsync(existing.Id, Arg.Any<CancellationToken>()).Returns(existing);
        _repository.ContractingPartyExistsAndIsActiveAsync(partyId, Arg.Any<CancellationToken>()).Returns(true);
        _repository.BrokerExistsAndIsActiveAsync(brokerId, Arg.Any<CancellationToken>()).Returns(true);
        _repository.IdentificationNumberExistsAsync("999", existing.Id, Arg.Any<CancellationToken>()).Returns(true);

        await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(
            new UpdateAffiliateCommand(existing.Id, partyId, brokerId, "Ana", "Gómez", "999"),
            CancellationToken.None));
    }

    [Fact]
    public async Task GetById_ShouldReturnAffiliateOrThrowNotFound()
    {
        var affiliate = new Affiliate(Guid.NewGuid(), Guid.NewGuid(), "Ana", "Gómez", "001");
        _repository.GetByIdAsync(affiliate.Id, Arg.Any<CancellationToken>()).Returns(affiliate);

        var handler = new GetAffiliateByIdQueryHandler(_repository);
        var result = await handler.Handle(new GetAffiliateByIdQuery(affiliate.Id), CancellationToken.None);
        Assert.Equal(affiliate.Id, result.Id);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new GetAffiliateByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public void Validators_ShouldValidateCreateAndUpdateCommands()
    {
        var createValidator = new CreateAffiliateCommandValidator();
        Assert.False(createValidator.Validate(new CreateAffiliateCommand(Guid.Empty, Guid.Empty, "", "", "")).IsValid);
        Assert.True(createValidator.Validate(new CreateAffiliateCommand(Guid.NewGuid(), Guid.NewGuid(), "Ana", "Gómez", "001")).IsValid);

        var updateValidator = new UpdateAffiliateCommandValidator();
        Assert.False(updateValidator.Validate(new UpdateAffiliateCommand(Guid.Empty, Guid.Empty, Guid.Empty, "", "", "")).IsValid);
        Assert.True(updateValidator.Validate(new UpdateAffiliateCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Ana", "Gómez", "001")).IsValid);
    }

    [Fact]
    public async Task GetAffiliates_QueryHandlerAndValidator_ShouldDelegateAndValidate()
    {
        var query = new GetAffiliatesQuery(Page: 1, PageSize: 10);
        var expected = new PagedResult<AffiliateResponse>([], 1, 10, 0);
        _repository.GetPagedAsync(query, Arg.Any<CancellationToken>()).Returns(expected);

        var handler = new GetAffiliatesQueryHandler(_repository);
        var result = await handler.Handle(query, CancellationToken.None);
        Assert.Same(expected, result);

        var validator = new GetAffiliatesQueryValidator();
        Assert.False(validator.Validate(new GetAffiliatesQuery(Page: 0, PageSize: 200)).IsValid);
        Assert.True(validator.Validate(new GetAffiliatesQuery(Page: 1, PageSize: 20, Search: "Ana")).IsValid);
    }
}
