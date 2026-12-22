using Microsoft.AspNetCore.Identity;
using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Users;

namespace TrainDrill.Infrastructure.Security;

internal sealed class PasswordHasher : IPasswordHasher
{
    // The framework's hasher ignores the user argument.
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(null!, password);
    }

    public bool Verify(string passwordHash, string password)
    {
        return _hasher.VerifyHashedPassword(null!, passwordHash, password) != PasswordVerificationResult.Failed;
    }
}
