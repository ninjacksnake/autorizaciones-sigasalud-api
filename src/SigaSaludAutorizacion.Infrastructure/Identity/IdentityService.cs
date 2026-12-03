using SigaSaludAutorizacion.Application.Abstractions.Security;
using Microsoft.AspNetCore.Identity;

namespace SigaSaludAutorizacion.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<ApplicationRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    public async Task<TokenUser?> AuthenticateAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByEmailAsync(
            email.Trim()
        );

        if (user is null || !user.IsActive)
        {
            return null;
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            password,
            lockoutOnFailure: true
        );

        if (!result.Succeeded)
        {
            return null;
        }

        // This login flow does not support MFA yet.
        // Fail closed for users who have enabled it.
        if (await _userManager.GetTwoFactorEnabledAsync(user))
        {
            return null;
        }

        cancellationToken.ThrowIfCancellationRequested();

        var roles = await _userManager.GetRolesAsync(user);

        var permissions = new HashSet<string>(
            StringComparer.Ordinal
        );

        var userClaims = await _userManager.GetClaimsAsync(user);

        foreach (var claim in userClaims)
        {
            if (claim.Type == "permission")
            {
                permissions.Add(claim.Value);
            }
        }

        foreach (var roleName in roles)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var role = await _roleManager.FindByNameAsync(roleName);

            if (role is null)
            {
                continue;
            }

            var roleClaims = await _roleManager.GetClaimsAsync(role);

            foreach (var claim in roleClaims)
            {
                if (claim.Type == "permission")
                {
                    permissions.Add(claim.Value);
                }
            }
        }

        return new TokenUser(
            user.Id,
            user.Email!,
            roles.ToArray(),
            permissions.ToArray()
        );
    }
}