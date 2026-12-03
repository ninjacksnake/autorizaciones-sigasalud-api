using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Abstractions.Security;
using SigaSaludAutorizacion.Domain.Policies;
using SigaSaludAutorizacion.Infrastructure.Identity;
using SigaSaludAutorizacion.Infrastructure.Persistence.Context;
using SigaSaludAutorizacion.Infrastructure.Policies;

namespace SigaSaludAutorizacion.Infrastructure.Tests.Identity;

public class IdentityServiceAndSeederTests
{
    private static ServiceProvider BuildIdentityProvider(string dbName)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddAuthentication();
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddDbContext<SigaSaludAutorizacionDbContext>(options =>
            options.UseInMemoryDatabase(dbName));
        services.AddApplicationIdentity();
        services.AddScoped<IIdentityService, IdentityService>();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task SeedAdministratorAsync_And_AuthenticateAsync_ShouldCreateUserRolesClaimsAndVerifyLogin()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var provider = BuildIdentityProvider(dbName);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SeedAdmin:Email"] = "admin@sigasalud.do",
                ["SeedAdmin:Password"] = "StrongAdminPass123!"
            })
            .Build();

        await IdentitySeeder.SeedAdministratorAsync(provider, config);

        using (var claimScope = provider.CreateScope())
        {
            var userManager = claimScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = claimScope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            var admin = await userManager.FindByEmailAsync("admin@sigasalud.do");
            Assert.NotNull(admin);
            await userManager.AddClaimAsync(admin, new Claim("permission", "authorization.create"));

            var role = await roleManager.FindByNameAsync("Administrator");
            Assert.NotNull(role);
            await roleManager.AddClaimAsync(role, new Claim("permission", "authorization.read"));
        }

        using var authScope = provider.CreateScope();
        var identityService = authScope.ServiceProvider.GetRequiredService<IIdentityService>();

        var validUser = await identityService.AuthenticateAsync("admin@sigasalud.do", "StrongAdminPass123!");
        Assert.NotNull(validUser);
        Assert.Contains("Administrator", validUser.Roles);
        Assert.Contains("authorization.create", validUser.Permissions);
        Assert.Contains("authorization.read", validUser.Permissions);

        var wrongPassword = await identityService.AuthenticateAsync("admin@sigasalud.do", "WrongPassword123!");
        Assert.Null(wrongPassword);

        var missingUser = await identityService.AuthenticateAsync("nobody@sigasalud.do", "StrongAdminPass123!");
        Assert.Null(missingUser);
    }

    [Fact]
    public async Task SeedAdministratorAsync_WithMissingCredentials_ShouldThrow()
    {
        await using var provider = BuildIdentityProvider(Guid.NewGuid().ToString());
        var emptyConfig = new ConfigurationBuilder().Build();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            IdentitySeeder.SeedAdministratorAsync(provider, emptyConfig));
    }

    [Fact]
    public async Task SeedAdministratorAsync_WithWeakPassword_ShouldThrow()
    {
        await using var provider = BuildIdentityProvider(Guid.NewGuid().ToString());
        var weakConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SeedAdmin:Email"] = "admin@sigasalud.do",
                ["SeedAdmin:Password"] = "weak"
            })
            .Build();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            IdentitySeeder.SeedAdministratorAsync(provider, weakConfig));
    }

    [Fact]
    public async Task AuthenticateAsync_InactiveOrTwoFactorUser_ShouldReturnNull()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var provider = BuildIdentityProvider(dbName);

        using (var setupScope = provider.CreateScope())
        {
            var userManager = setupScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var inactive = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = "inactive@sigasalud.do",
                Email = "inactive@sigasalud.do",
                IsActive = false
            };
            await userManager.CreateAsync(inactive, "StrongPass123!");

            var mfaUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = "mfa@sigasalud.do",
                Email = "mfa@sigasalud.do",
                IsActive = true,
                TwoFactorEnabled = true
            };
            await userManager.CreateAsync(mfaUser, "StrongPass123!");
        }

        using var scope = provider.CreateScope();
        var identityService = scope.ServiceProvider.GetRequiredService<IIdentityService>();

        Assert.Null(await identityService.AuthenticateAsync("inactive@sigasalud.do", "StrongPass123!"));
        Assert.Null(await identityService.AuthenticateAsync("mfa@sigasalud.do", "StrongPass123!"));
    }

    [Fact]
    public void AddInfrastructure_ShouldRegisterDependenciesAndValidateOptions()
    {
        var key = Convert.ToBase64String(new byte[32]);
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:SigaSaludAuthorization"] = "Server=localhost;Database=TestDb;Trusted_Connection=True;",
                ["Jwt:Issuer"] = "HealthAuthorization",
                ["Jwt:Audience"] = "HealthAuthorization.Client",
                ["Jwt:SecretKey"] = key,
                ["Jwt:ExpiryMinutes"] = "15",
                ["CostSharing:ArsPercentage"] = "0.70",
                ["CostSharing:AffiliatePercentage"] = "0.30",
                ["Outbox:Enabled"] = "false"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(config);
        services.AddInfrastructure(config);

        using var provider = services.BuildServiceProvider();
        Assert.NotNull(provider.GetService<ICostSharingPolicyProvider>());
        Assert.NotNull(provider.GetService<ITokenService>());
        Assert.NotNull(provider.GetService<IAuthorizationWriteRepository>());
        Assert.NotNull(provider.GetService<IAuthorizationReadRepository>());
        Assert.Equal(0.70m, provider.GetRequiredService<IOptions<CostSharingOptions>>().Value.ArsPercentage);

        var emptyConfig = new ConfigurationBuilder().Build();
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddInfrastructure(emptyConfig));
    }
}
