using FluentValidation;
using SigaSaludAutorizacion.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace SigaSaludAutorizacion.Application;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(ApplicationExtensions).Assembly;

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