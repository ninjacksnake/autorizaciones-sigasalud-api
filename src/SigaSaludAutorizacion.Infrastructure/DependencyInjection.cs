using SigaSaludAutorizacion.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SigaSaludAutorizacion.Application.Abstractions.Security;
using SigaSaludAutorizacion.Infrastructure.Identity;

namespace SigaSaludAutorizacion.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SigaSaludAuthorization");
        
        services.AddDbContext<SigaSaludAutorizacionDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IIdentityService, IdentityService>();
        return services;
    }
}