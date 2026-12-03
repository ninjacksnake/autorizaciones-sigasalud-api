using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using SigaSaludAutorizacion.Application.Abstractions.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace SigaSaludAutorizacion.Infrastructure.Security;

public sealed class JwtTokenService : ITokenService
{
    private readonly JwtOptions _options;
    private readonly TimeProvider _timeProvider;

    public JwtTokenService(
        IOptions<JwtOptions> options,
        TimeProvider timeProvider)
    {
        _options = options.Value;
        _timeProvider = timeProvider;
    }

    public AccessToken GenerateAccessToken(TokenUser user)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var expiresAt = now.AddMinutes(
            _options.ExpiryMinutes
        );

        var claims = new List<Claim>
        {
            new(
                JwtRegisteredClaimNames.Sub,
                user.Id.ToString()
            ),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()
            ),

            new(
                JwtRegisteredClaimNames.Iat,
                EpochTime.GetIntDate(now).ToString(),
                ClaimValueTypes.Integer64
            )
        };

        claims.AddRange(
            user.Roles
                .Distinct()
                .Select(role => new Claim("role", role))
        );

        claims.AddRange(
            user.Permissions
                .Distinct()
                .Select(permission =>
                    new Claim("permission", permission))
        );

        var signingKey = new SymmetricSecurityKey(
            Convert.FromBase64String(_options.SecretKey)
        );

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256
        );

        var jwt = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var token = new JwtSecurityTokenHandler()
            .WriteToken(jwt);

        return new AccessToken(token, expiresAt);
    }
}