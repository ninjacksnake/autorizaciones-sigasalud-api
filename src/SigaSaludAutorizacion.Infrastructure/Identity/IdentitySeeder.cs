using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SigaSaludAutorizacion.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAdministratorAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Administrator seed credentials are missing."
            );
        }

        using var scope = serviceProvider.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<ApplicationRole>>();

        const string roleName = "Administrator";

        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var role = new ApplicationRole
            {
                Id = Guid.NewGuid(),
                Name = roleName,
                Description = "System administrator"
            };

            EnsureSucceeded(
                await roleManager.CreateAsync(role)
            );
        }

        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FirstName = "System",
                LastName = "Administrator",
                IsActive = true,
                LockoutEnabled = true,
                CreatedAt = DateTime.UtcNow
            };

            EnsureSucceeded(
                await userManager.CreateAsync(user, password)
            );

            EnsureSucceeded(
                await userManager.AddToRoleAsync(user, roleName)
            );
        }
        else if (!await userManager.IsInRoleAsync(user, roleName))
        {
            throw new InvalidOperationException(
                "The configured seed account already exists " +
                "without the administrator role. Manual review required."
            );
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var codes = string.Join(
                ", ",
                result.Errors.Select(x => x.Code)
            );

            throw new InvalidOperationException(
                $"Identity initialization failed: {codes}"
            );
        }
    }
}