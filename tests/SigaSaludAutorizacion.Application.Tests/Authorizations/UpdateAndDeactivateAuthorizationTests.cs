using Mapster;
using NSubstitute;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.DeactivateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.UpdateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Application.Mapping;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Exceptions;
using SigaSaludAutorizacion.Domain.Policies;

namespace SigaSaludAutorizacion.Application.Tests.Authorizations;

public class UpdateAndDeactivateAuthorizationTests
{
    private readonly IAuthorizationWriteRepository _writeRepository = Substitute.For<IAuthorizationWriteRepository>();
    private readonly IAuthorizationReadRepository _readRepository = Substitute.For<IAuthorizationReadRepository>();
    private readonly ICostSharingPolicyProvider _policyProvider = Substitute.For<ICostSharingPolicyProvider>();
    private readonly TypeAdapterConfig _mapperConfig = new();

    public UpdateAndDeactivateAuthorizationTests()
    {
        AuthorizationMappingConfig.Register(_mapperConfig);
        _policyProvider.GetPolicy(Arg.Any<Guid>(), Arg.Any<Guid>())
            .Returns(CostSharingPolicy.Standard);
    }

    [Fact]
    public async Task Update_ValidCommand_ShouldReplaceDetailsSetRowVersionAndEmitOutbox()
    {
        var detail = AuthorizationDetail.Create(Guid.NewGuid(), 200m, CostSharingPolicy.Standard);
        var authorization = Authorization.Create(Guid.NewGuid(), Guid.NewGuid(), [detail]);
        var newAffiliateId = Guid.NewGuid();
        var newProviderId = Guid.NewGuid();
        var newServiceTypeId = Guid.NewGuid();
        var rowVersionBase64 = Convert.ToBase64String(new byte[] { 1, 2, 3, 4 });

        _writeRepository.GetByIdWithDetailsAsync(authorization.Id, Arg.Any<CancellationToken>())
            .Returns(authorization);
        _writeRepository.AffiliateExistsAndIsActiveAsync(newAffiliateId, Arg.Any<CancellationToken>()).Returns(true);
        _writeRepository.ProviderExistsAndIsActiveAsync(newProviderId, Arg.Any<CancellationToken>()).Returns(true);
        _writeRepository.GetExistingActiveServiceTypeIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new HashSet<Guid> { newServiceTypeId });

        var handler = new UpdateAuthorizationCommandHandler(
            _writeRepository, _readRepository, _policyProvider, _mapperConfig);

        var result = await handler.Handle(
            new UpdateAuthorizationCommand(
                authorization.Id,
                newAffiliateId,
                newProviderId,
                [new AuthorizationDetailItemRequest(newServiceTypeId, 1000m)],
                rowVersionBase64),
            CancellationToken.None);

        Assert.Equal(1000m, result.TotalClaimedAmount);
        Assert.Equal(700m, result.TotalArsAmount);
        Assert.Equal(300m, result.TotalAffiliateAmount);

        _writeRepository.Received(1).SetOriginalRowVersion(authorization, Arg.Any<byte[]>());
        _writeRepository.Received(1).ReplaceDetails(
            authorization,
            Arg.Is<IReadOnlyCollection<AuthorizationDetail>>(d => d.Count == 1),
            Arg.Is<IReadOnlyCollection<AuthorizationDetail>>(d => d.Count == 1));
        await _writeRepository.Received(1).AddOutboxMessageAsync(
            Arg.Is<OutboxMessage>(m => m.EventType == "AuthorizationUpdated"),
            Arg.Any<CancellationToken>());
        await _writeRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_MissingAuthorization_ShouldThrowNotFoundException()
    {
        var handler = new UpdateAuthorizationCommandHandler(
            _writeRepository, _readRepository, _policyProvider, _mapperConfig);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new UpdateAuthorizationCommand(
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.NewGuid(),
                [new AuthorizationDetailItemRequest(Guid.NewGuid(), 100m)]),
            CancellationToken.None));
    }

    [Fact]
    public async Task Update_InactiveAuthorization_ShouldThrowDomainException()
    {
        var detail = AuthorizationDetail.Create(Guid.NewGuid(), 200m, CostSharingPolicy.Standard);
        var authorization = Authorization.Create(Guid.NewGuid(), Guid.NewGuid(), [detail]);
        authorization.Deactivate();

        var serviceTypeId = Guid.NewGuid();
        _writeRepository.GetByIdWithDetailsAsync(authorization.Id, Arg.Any<CancellationToken>()).Returns(authorization);
        _writeRepository.AffiliateExistsAndIsActiveAsync(authorization.AffiliateId, Arg.Any<CancellationToken>()).Returns(true);
        _writeRepository.ProviderExistsAndIsActiveAsync(authorization.ProviderId, Arg.Any<CancellationToken>()).Returns(true);
        _writeRepository.GetExistingActiveServiceTypeIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new HashSet<Guid> { serviceTypeId });

        var handler = new UpdateAuthorizationCommandHandler(
            _writeRepository, _readRepository, _policyProvider, _mapperConfig);

        await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateAuthorizationCommand(
                authorization.Id,
                authorization.AffiliateId,
                authorization.ProviderId,
                [new AuthorizationDetailItemRequest(serviceTypeId, 500m)]),
            CancellationToken.None));
    }

    [Fact]
    public async Task Deactivate_ActiveAuthorization_ShouldSoftDeleteAndEmitOutbox()
    {
        var detail = AuthorizationDetail.Create(Guid.NewGuid(), 200m, CostSharingPolicy.Standard);
        var authorization = Authorization.Create(Guid.NewGuid(), Guid.NewGuid(), [detail]);
        _writeRepository.GetByIdWithDetailsAsync(authorization.Id, Arg.Any<CancellationToken>()).Returns(authorization);

        var handler = new DeactivateAuthorizationCommandHandler(_writeRepository);
        await handler.Handle(new DeactivateAuthorizationCommand(authorization.Id), CancellationToken.None);

        Assert.False(authorization.IsActive);
        await _writeRepository.Received(1).AddOutboxMessageAsync(
            Arg.Is<OutboxMessage>(m => m.EventType == "AuthorizationDeactivated"),
            Arg.Any<CancellationToken>());
        await _writeRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Deactivate_AlreadyInactive_ShouldNotSaveOrEmitOutbox()
    {
        var detail = AuthorizationDetail.Create(Guid.NewGuid(), 200m, CostSharingPolicy.Standard);
        var authorization = Authorization.Create(Guid.NewGuid(), Guid.NewGuid(), [detail]);
        authorization.Deactivate();

        _writeRepository.GetByIdWithDetailsAsync(authorization.Id, Arg.Any<CancellationToken>()).Returns(authorization);

        var handler = new DeactivateAuthorizationCommandHandler(_writeRepository);
        await handler.Handle(new DeactivateAuthorizationCommand(authorization.Id), CancellationToken.None);

        await _writeRepository.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Deactivate_MissingAuthorization_ShouldThrowNotFoundException()
    {
        var handler = new DeactivateAuthorizationCommandHandler(_writeRepository);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new DeactivateAuthorizationCommand(Guid.NewGuid()), CancellationToken.None));
    }
}
