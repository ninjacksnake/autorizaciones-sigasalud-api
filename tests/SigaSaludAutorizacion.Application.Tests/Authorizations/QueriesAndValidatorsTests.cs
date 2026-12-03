using FluentValidation;
using MediatR;
using NSubstitute;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Common.Behaviors;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.CreateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.DeactivateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.UpdateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizationById;
using SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizations;
using SigaSaludAutorizacion.Application.Features.Catalogs.Queries.GetCatalogs;

namespace SigaSaludAutorizacion.Application.Tests.Authorizations;

public class QueriesAndValidatorsTests
{
    private readonly IAuthorizationReadRepository _readRepository = Substitute.For<IAuthorizationReadRepository>();

    [Fact]
    public async Task GetAuthorizationsQueryHandler_ShouldDelegateToReadRepository()
    {
        var query = new GetAuthorizationsQuery(Page: 2, PageSize: 10);
        var expected = new PagedResult<AuthorizationSummaryDto>([], 2, 10, 25);
        _readRepository.GetPagedAsync(query, Arg.Any<CancellationToken>()).Returns(expected);

        var handler = new GetAuthorizationsQueryHandler(_readRepository);
        var result = await handler.Handle(query, CancellationToken.None);

        Assert.Same(expected, result);
        Assert.Equal(3, result.TotalPages);
    }

    [Fact]
    public async Task GetAuthorizationByIdQueryHandler_ShouldReturnOrThrowNotFound()
    {
        var id = Guid.NewGuid();
        var dto = new AuthorizationDetailResponse(
            id, Guid.NewGuid(), "Carlos Mendoza", "001", Guid.NewGuid(),
            "Clínica", "Clínica", true, DateTime.UtcNow, null, null, 100m, 70m, 30m, []);

        _readRepository.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(dto);

        var handler = new GetAuthorizationByIdQueryHandler(_readRepository);
        var found = await handler.Handle(new GetAuthorizationByIdQuery(id), CancellationToken.None);
        Assert.Equal(id, found.Id);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new GetAuthorizationByIdQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task GetCatalogsQueryHandler_ShouldReturnCatalogs()
    {
        var catalogs = new CatalogsResponse([], [], [], [], [], []);
        _readRepository.GetCatalogsAsync(Arg.Any<CancellationToken>()).Returns(catalogs);

        var handler = new GetCatalogsQueryHandler(_readRepository);
        var result = await handler.Handle(new GetCatalogsQuery(), CancellationToken.None);

        Assert.Same(catalogs, result);
    }

    [Fact]
    public void CreateValidator_ShouldRejectEmptyDetailsAndNegativeAmounts()
    {
        var validator = new CreateAuthorizationCommandValidator();

        var invalidEmpty = validator.Validate(new CreateAuthorizationCommand(Guid.Empty, Guid.Empty, []));
        Assert.False(invalidEmpty.IsValid);

        var invalidAmount = validator.Validate(new CreateAuthorizationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            [new AuthorizationDetailItemRequest(Guid.NewGuid(), -5m)]));
        Assert.False(invalidAmount.IsValid);

        var valid = validator.Validate(new CreateAuthorizationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            [new AuthorizationDetailItemRequest(Guid.NewGuid(), 100.50m)]));
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void UpdateAndQueryValidators_ShouldValidateFields()
    {
        var updateValidator = new UpdateAuthorizationCommandValidator();
        Assert.False(updateValidator.Validate(new UpdateAuthorizationCommand(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            [new AuthorizationDetailItemRequest(Guid.NewGuid(), 100m)],
            "not-base64!")).IsValid);

        Assert.True(updateValidator.Validate(new UpdateAuthorizationCommand(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            [new AuthorizationDetailItemRequest(Guid.NewGuid(), 100m)],
            Convert.ToBase64String(new byte[] { 1, 2 }))).IsValid);

        var queryValidator = new GetAuthorizationsQueryValidator();
        Assert.False(queryValidator.Validate(new GetAuthorizationsQuery(Page: 0, PageSize: 200)).IsValid);
        Assert.False(queryValidator.Validate(new GetAuthorizationsQuery(
            FromDateUtc: DateTime.UtcNow, ToDateUtc: DateTime.UtcNow.AddDays(-1))).IsValid);
        Assert.True(queryValidator.Validate(new GetAuthorizationsQuery()).IsValid);

        Assert.False(new GetAuthorizationByIdQueryValidator().Validate(new GetAuthorizationByIdQuery(Guid.Empty)).IsValid);
        Assert.False(new DeactivateAuthorizationCommandValidator().Validate(new DeactivateAuthorizationCommand(Guid.Empty)).IsValid);
    }

    [Fact]
    public async Task ValidationBehavior_ShouldThrowWhenInvalidAndPassThroughWhenValid()
    {
        var behavior = new ValidationBehavior<DeactivateAuthorizationCommand, Unit>(
            [new DeactivateAuthorizationCommandValidator()]);

        await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(
                new DeactivateAuthorizationCommand(Guid.Empty),
                _ => Task.FromResult(Unit.Value),
                CancellationToken.None));

        var result = await behavior.Handle(
            new DeactivateAuthorizationCommand(Guid.NewGuid()),
            _ => Task.FromResult(Unit.Value),
            CancellationToken.None);

        Assert.Equal(Unit.Value, result);
    }
}
