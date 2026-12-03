using Mapster;
using NSubstitute;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.CreateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Application.Mapping;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Policies;

namespace SigaSaludAutorizacion.Application.Tests.Authorizations;

public class CreateAuthorizationCommandHandlerTests
{
    private readonly IAuthorizationWriteRepository _writeRepository = Substitute.For<IAuthorizationWriteRepository>();
    private readonly IAuthorizationReadRepository _readRepository = Substitute.For<IAuthorizationReadRepository>();
    private readonly ICostSharingPolicyProvider _policyProvider = Substitute.For<ICostSharingPolicyProvider>();
    private readonly TypeAdapterConfig _mapperConfig = new();

    public CreateAuthorizationCommandHandlerTests()
    {
        AuthorizationMappingConfig.Register(_mapperConfig);
        _policyProvider.GetPolicy(Arg.Any<Guid>(), Arg.Any<Guid>())
            .Returns(CostSharingPolicy.Standard);
    }

    private CreateAuthorizationCommandHandler CreateHandler() =>
        new(_writeRepository, _readRepository, _policyProvider, _mapperConfig);

    [Fact]
    public async Task Handle_ValidCommand_ShouldPersistAuthorizationAndOutboxAndCompute7030Split()
    {
        var affiliateId = Guid.NewGuid();
        var providerId = Guid.NewGuid();
        var serviceTypeId = Guid.NewGuid();

        _writeRepository.AffiliateExistsAndIsActiveAsync(affiliateId, Arg.Any<CancellationToken>()).Returns(true);
        _writeRepository.ProviderExistsAndIsActiveAsync(providerId, Arg.Any<CancellationToken>()).Returns(true);
        _writeRepository.GetExistingActiveServiceTypeIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new HashSet<Guid> { serviceTypeId });

        var command = new CreateAuthorizationCommand(
            affiliateId,
            providerId,
            [new AuthorizationDetailItemRequest(serviceTypeId, 1000m)],
            "idem-123");

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal(affiliateId, result.AffiliateId);
        Assert.Equal(providerId, result.ProviderId);
        Assert.True(result.IsActive);
        Assert.Equal(1000m, result.TotalClaimedAmount);
        Assert.Equal(700m, result.TotalArsAmount);
        Assert.Equal(300m, result.TotalAffiliateAmount);

        await _writeRepository.Received(1).AddAsync(
            Arg.Is<Authorization>(a => a.IdempotencyKey == "idem-123" && a.Details.Count == 1),
            Arg.Any<CancellationToken>());
        await _writeRepository.Received(1).AddOutboxMessageAsync(
            Arg.Is<OutboxMessage>(m => m.EventType == "AuthorizationCreated"),
            Arg.Any<CancellationToken>());
        await _writeRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicateIdempotencyKey_ShouldReturnExistingWithoutInserting()
    {
        var detail = AuthorizationDetail.Create(Guid.NewGuid(), 500m, CostSharingPolicy.Standard);
        var existing = Authorization.Create(Guid.NewGuid(), Guid.NewGuid(), [detail], "idem-dup");

        _writeRepository.GetByIdempotencyKeyAsync("idem-dup", Arg.Any<CancellationToken>())
            .Returns(existing);

        var command = new CreateAuthorizationCommand(
            existing.AffiliateId,
            existing.ProviderId,
            [new AuthorizationDetailItemRequest(detail.ServiceTypeId, 500m)],
            "idem-dup");

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal(existing.Id, result.Id);
        await _writeRepository.DidNotReceive().AddAsync(Arg.Any<Authorization>(), Arg.Any<CancellationToken>());
        await _writeRepository.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MissingAffiliate_ShouldThrowNotFoundException()
    {
        var affiliateId = Guid.NewGuid();
        _writeRepository.AffiliateExistsAndIsActiveAsync(affiliateId, Arg.Any<CancellationToken>()).Returns(false);

        var command = new CreateAuthorizationCommand(
            affiliateId,
            Guid.NewGuid(),
            [new AuthorizationDetailItemRequest(Guid.NewGuid(), 100m)]);

        await Assert.ThrowsAsync<NotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_MissingProvider_ShouldThrowNotFoundException()
    {
        var affiliateId = Guid.NewGuid();
        var providerId = Guid.NewGuid();
        _writeRepository.AffiliateExistsAndIsActiveAsync(affiliateId, Arg.Any<CancellationToken>()).Returns(true);
        _writeRepository.ProviderExistsAndIsActiveAsync(providerId, Arg.Any<CancellationToken>()).Returns(false);

        var command = new CreateAuthorizationCommand(
            affiliateId,
            providerId,
            [new AuthorizationDetailItemRequest(Guid.NewGuid(), 100m)]);

        await Assert.ThrowsAsync<NotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_MissingServiceType_ShouldThrowNotFoundException()
    {
        var affiliateId = Guid.NewGuid();
        var providerId = Guid.NewGuid();
        _writeRepository.AffiliateExistsAndIsActiveAsync(affiliateId, Arg.Any<CancellationToken>()).Returns(true);
        _writeRepository.ProviderExistsAndIsActiveAsync(providerId, Arg.Any<CancellationToken>()).Returns(true);
        _writeRepository.GetExistingActiveServiceTypeIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new HashSet<Guid>());

        var command = new CreateAuthorizationCommand(
            affiliateId,
            providerId,
            [new AuthorizationDetailItemRequest(Guid.NewGuid(), 100m)]);

        await Assert.ThrowsAsync<NotFoundException>(() => CreateHandler().Handle(command, CancellationToken.None));
    }
}
