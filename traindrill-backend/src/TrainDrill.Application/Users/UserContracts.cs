using System.ComponentModel.DataAnnotations;
using TrainDrill.Domain.Users;

namespace TrainDrill.Application.Users;

public sealed record CreateUserRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MinLength(8), MaxLength(128)] string Password,
    [Required, MaxLength(200)] string FullName,
    [Required] UserRole? Role);

/// <param name="Password">Leave out to keep the current password.</param>
public sealed record UpdateUserRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MaxLength(200)] string FullName,
    [Required] UserRole? Role,
    [Required] bool? IsActive,
    [MinLength(8), MaxLength(128)] string? Password);

public sealed record UserDto(
    Guid Id,
    string Email,
    string FullName,
    UserRole Role,
    bool IsActive,
    DateTimeOffset CreatedAt);

public interface IUserQueries
{
    Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken ct);
    Task<UserDto?> GetAsync(Guid id, CancellationToken ct);
}
