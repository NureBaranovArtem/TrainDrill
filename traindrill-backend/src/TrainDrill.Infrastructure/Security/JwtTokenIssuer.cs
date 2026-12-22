using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TrainDrill.Application.Auth;
using TrainDrill.Domain.Users;

namespace TrainDrill.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string Issuer = "traindrill";
    public const string RoleClaim = "role";

    [Required, MinLength(32)]
    public string Key { get; set; } = "";

    public SymmetricSecurityKey GetSigningKey()
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
    }
}

internal sealed class JwtTokenIssuer(IOptions<JwtOptions> options, TimeProvider clock) : ITokenIssuer
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(2);

    public AccessToken Issue(User user)
    {
        var now = clock.GetUtcNow();
        var expires = now + Lifetime;
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtOptions.Issuer,
            Audience = JwtOptions.Issuer,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtOptions.RoleClaim, user.Role.ToString())
            ]),
            SigningCredentials = new SigningCredentials(options.Value.GetSigningKey(), SecurityAlgorithms.HmacSha256)
        });
        return new AccessToken(token, expires);
    }
}
