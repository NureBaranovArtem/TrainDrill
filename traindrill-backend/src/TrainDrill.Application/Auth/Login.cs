using System.ComponentModel.DataAnnotations;
using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Users;

namespace TrainDrill.Application.Auth;

public sealed record LoginRequest([Required] string Email, [Required] string Password);

public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt, string FullName, UserRole Role);

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAt);

public interface ITokenIssuer
{
    AccessToken Issue(User user);
}

public sealed class LoginHandler(IUserRepository users, IPasswordHasher hasher, ITokenIssuer tokens)
{
    public async Task<LoginResponse> HandleAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.GetByEmailAsync(User.NormalizeEmail(request.Email), ct);
        if (user is null || !user.IsActive || !hasher.Verify(user.PasswordHash, request.Password))
        {
            throw new InvalidCredentialsException();
        }

        var token = tokens.Issue(user);
        return new LoginResponse(token.Value, token.ExpiresAt, user.FullName, user.Role);
    }
}
