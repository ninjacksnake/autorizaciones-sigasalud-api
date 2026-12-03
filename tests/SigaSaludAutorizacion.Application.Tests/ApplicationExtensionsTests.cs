using Mapster;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

namespace SigaSaludAutorizacion.Application.Tests;

public class ApplicationExtensionsTests
{
    [Fact]
    public void AddApplication_ShouldRegisterMediatRValidatorsAndMapsterConfig()
    {
        var services = new ServiceCollection();
        services.AddApplication();

        Assert.Contains(services, d => d.ServiceType == typeof(TypeAdapterConfig));
        Assert.Contains(services, d => d.ServiceType == typeof(ISender));
        Assert.Contains(services, d => d.ServiceType == typeof(FluentValidation.IValidator<Features.Authorizations.Commands.CreateAuthorization.CreateAuthorizationCommand>));

        var summary = new AuthorizationSummaryDto(
            Guid.NewGuid(), Guid.NewGuid(), "Carlos", "001", Guid.NewGuid(),
            "Clínica", "Clínica", true, DateTime.UtcNow, null, 1, 100m, 70m, 30m);
        var detailItem = new AuthorizationDetailItemDto(
            Guid.NewGuid(), Guid.NewGuid(), "CON", "Consulta", 100m, 70m, 30m);
        Assert.Equal(100m, summary.TotalClaimedAmount);
        Assert.Equal("CON", detailItem.ServiceTypeCode);
    }
}
