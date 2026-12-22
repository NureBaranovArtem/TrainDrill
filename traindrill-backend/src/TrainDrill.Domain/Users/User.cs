using TrainDrill.Domain.Common;

namespace TrainDrill.Domain.Users;

public enum UserRole
{
    Admin,
    Organizer
}

public sealed class User
{
    private User() { }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string FullName { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static User Create(string email, string passwordHash, string fullName, UserRole role, DateTimeOffset now)
    {
        return new User
        {
            Id = Guid.CreateVersion7(),
            Email = NormalizeEmail(email),
            PasswordHash = passwordHash,
            FullName = Guard.Required(fullName, "Full name"),
            Role = role,
            IsActive = true,
            CreatedAt = now
        };
    }

    public void Update(string email, string fullName, UserRole role, bool isActive, Guid changedBy)
    {
        // Guarantees that at least one active admin always remains.
        if (changedBy == Id && (!isActive || role != Role))
        {
            throw new ConflictException("You can't disable yourself or change your own role.");
        }

        Email = NormalizeEmail(email);
        FullName = Guard.Required(fullName, "Full name");
        Role = role;
        IsActive = isActive;
    }

    public void ChangePassword(string passwordHash)
    {
        PasswordHash = passwordHash;
    }

    public void EnsureCanBeDeletedBy(Guid userId)
    {
        if (userId == Id)
        {
            throw new ConflictException("You can't delete yourself.");
        }
    }

    public static string NormalizeEmail(string email)
    {
        return Guard.Required(email, "Email").ToLowerInvariant();
    }
}
