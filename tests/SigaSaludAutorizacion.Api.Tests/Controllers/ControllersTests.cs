using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using SigaSaludAutorizacion.Api.Controllers;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Affiliates.Commands.CreateAffiliate;
using SigaSaludAutorizacion.Application.Features.Affiliates.Commands.UpdateAffiliate;
using SigaSaludAutorizacion.Application.Features.Affiliates.DTOs;
using SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliateById;
using SigaSaludAutorizacion.Application.Features.Affiliates.Queries.GetAffiliates;
using SigaSaludAutorizacion.Application.Features.Authentication.Commands.Login;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.CreateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.DeactivateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.Commands.UpdateAuthorization;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizationById;
using SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizations;
using SigaSaludAutorizacion.Application.Features.Catalogs.Queries.GetCatalogs;

namespace SigaSaludAutorizacion.Api.Tests.Controllers;

public class ControllersTests
{
    private readonly ISender _sender = Substitute.For<ISender>();

    private static ControllerContext CreateControllerContext() =>
        new() { HttpContext = new DefaultHttpContext() };

    [Fact]
    public async Task AuthController_Login_ShouldReturnOkWithNoStoreHeader()
    {
        var expected = new LoginResponse("jwt-token", DateTime.UtcNow.AddMinutes(15));
        _sender.Send(Arg.Any<LoginCommand>(), Arg.Any<CancellationToken>()).Returns(expected);

        var controller = new AuthController(_sender)
        {
            ControllerContext = CreateControllerContext()
        };

        var actionResult = await controller.Login(
            new LoginCommand("admin@example.com", "Password123!"),
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        Assert.Same(expected, ok.Value);
        Assert.Equal("no-store", controller.Response.Headers.CacheControl.ToString());
    }

    [Fact]
    public async Task AuthorizationsController_AllEndpoints_ShouldDispatchMediatRCommandsAndQueries()
    {
        var id = Guid.NewGuid();
        var detailDto = new AuthorizationDetailResponse(
            id, Guid.NewGuid(), "Carlos", "001", Guid.NewGuid(), "Clínica", "Clínica",
            true, DateTime.UtcNow, null, null, 100m, 70m, 30m, []);
        var pagedDto = new PagedResult<AuthorizationSummaryDto>([], 1, 20, 0);

        _sender.Send(Arg.Any<CreateAuthorizationCommand>(), Arg.Any<CancellationToken>()).Returns(detailDto);
        _sender.Send(Arg.Any<UpdateAuthorizationCommand>(), Arg.Any<CancellationToken>()).Returns(detailDto);
        _sender.Send(Arg.Any<GetAuthorizationsQuery>(), Arg.Any<CancellationToken>()).Returns(pagedDto);
        _sender.Send(Arg.Any<GetAuthorizationByIdQuery>(), Arg.Any<CancellationToken>()).Returns(detailDto);

        var controller = new AuthorizationsController(_sender)
        {
            ControllerContext = CreateControllerContext()
        };

        var createResult = await controller.Create(
            new CreateAuthorizationRequest(Guid.NewGuid(), Guid.NewGuid(), [new AuthorizationDetailItemRequest(Guid.NewGuid(), 100m)]),
            "idem-1",
            CancellationToken.None);
        var created = Assert.IsType<CreatedAtActionResult>(createResult.Result);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);

        var updateResult = await controller.Update(
            id,
            new UpdateAuthorizationRequest(Guid.NewGuid(), Guid.NewGuid(), [new AuthorizationDetailItemRequest(Guid.NewGuid(), 100m)]),
            CancellationToken.None);
        Assert.IsType<OkObjectResult>(updateResult.Result);

        var getAllResult = await controller.GetAll(null, null, null, null, null, null, null);
        Assert.IsType<OkObjectResult>(getAllResult.Result);

        var getByIdResult = await controller.GetById(id, CancellationToken.None);
        Assert.IsType<OkObjectResult>(getByIdResult.Result);

        var deleteResult = await controller.Deactivate(id, CancellationToken.None);
        Assert.IsType<NoContentResult>(deleteResult);
        await _sender.Received(1).Send(Arg.Is<DeactivateAuthorizationCommand>(c => c.Id == id), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CatalogsController_GetAll_ShouldReturnOkWithCatalogs()
    {
        var catalogs = new CatalogsResponse([], [], [], [], [], []);
        _sender.Send(Arg.Any<GetCatalogsQuery>(), Arg.Any<CancellationToken>()).Returns(catalogs);

        var controller = new CatalogsController(_sender)
        {
            ControllerContext = CreateControllerContext()
        };

        var result = await controller.GetAll(CancellationToken.None);
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(catalogs, ok.Value);
    }

    [Fact]
    public async Task AffiliatesController_CreateGetAndUpdate_ShouldDispatchMediatRCommandsAndQueries()
    {
        var id = Guid.NewGuid();
        var response = new AffiliateResponse(id, Guid.NewGuid(), Guid.NewGuid(), "Laura", "Martínez", "402", true);

        _sender.Send(Arg.Any<CreateAffiliateCommand>(), Arg.Any<CancellationToken>()).Returns(response);
        _sender.Send(Arg.Any<GetAffiliateByIdQuery>(), Arg.Any<CancellationToken>()).Returns(response);
        _sender.Send(Arg.Any<UpdateAffiliateCommand>(), Arg.Any<CancellationToken>()).Returns(response);

        var controller = new AffiliatesController(_sender)
        {
            ControllerContext = CreateControllerContext()
        };

        var createResult = await controller.Create(
            new CreateAffiliateRequest(response.ContractingPartyId, response.BrokerId, "Laura", "Martínez", "402"),
            CancellationToken.None);
        var created = Assert.IsType<CreatedAtActionResult>(createResult.Result);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);

        var getResult = await controller.GetById(id, CancellationToken.None);
        Assert.IsType<OkObjectResult>(getResult.Result);

        var paged = new PagedResult<AffiliateResponse>([response], 1, 20, 1);
        _sender.Send(Arg.Any<GetAffiliatesQuery>(), Arg.Any<CancellationToken>()).Returns(paged);
        var getAllResult = await controller.GetAll(null, null, null, null);
        Assert.IsType<OkObjectResult>(getAllResult.Result);

        var updateResult = await controller.Update(
            id,
            new UpdateAffiliateRequest(response.ContractingPartyId, response.BrokerId, "Laura", "Martínez", "402", true),
            CancellationToken.None);
        Assert.IsType<OkObjectResult>(updateResult.Result);
    }
}
