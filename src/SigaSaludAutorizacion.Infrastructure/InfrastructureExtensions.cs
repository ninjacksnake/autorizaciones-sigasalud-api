using SigaSaludAutorizacion.Infrastructure.Identity;
using SigaSaludAutorizacion.Infrastructure.Persistence.Context;
using SigaSaludAutorizacion.Application.Abstractions.Security;
using SigaSaludAutorizacion.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SigaSaludAutorizacion.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SigaSaludAuthorization");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'SigaSaludAuthorization' not found.");
        }

        services.AddDbContext<SigaSaludAutorizacionDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddApplicationIdentity();

        services.AddOptions<JwtOptions>()
    .Bind(configuration.GetSection(JwtOptions.SectionName))
    .Validate(options =>
        !string.IsNullOrWhiteSpace(options.Issuer),
        "JWT Issuer is required.")
    .Validate(options =>
        !string.IsNullOrWhiteSpace(options.Audience),
        "JWT Audience is required.")
    .Validate(options =>
        options.ExpiryMinutes is >= 1 and <= 60,
        "JWT expiration must be between 1 and 60 minutes.")
    .Validate(options =>
    {
        try
        {
            return Convert.FromBase64String(
                options.SecretKey
            ).Length >= 32;
        }
        catch (FormatException)
        {
            return false;
        }
    }, "JWT signing key must contain at least 256 bits.")
    .ValidateOnStart();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        services.AddScoped<ITokenService, JwtTokenService>();

        return services;
    }
}