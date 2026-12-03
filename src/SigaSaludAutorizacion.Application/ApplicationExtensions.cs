using FluentValidation;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using SigaSaludAutorizacion.Application.Common.Behaviors;
using SigaSaludAutorizacion.Application.Mapping;

namespace SigaSaludAutorizacion.Application;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(ApplicationExtensions).Assembly;

        var mapperConfig = new TypeAdapterConfig();
        AuthorizationMappingConfig.Register(mapperConfig);
        services.AddSingleton(mapperConfig);

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);

            configuration.AddOpenBehavior(
                typeof(ValidationBehavior<,>)
            );
        });

        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
