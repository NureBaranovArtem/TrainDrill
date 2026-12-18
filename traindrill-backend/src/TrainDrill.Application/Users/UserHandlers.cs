using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Users;

namespace TrainDrill.Application.Users;

public sealed class CreateUserHandler(
    IUserRepository users, IPasswordHasher hasher, IAuditLog audit, IUnitOfWork unitOfWork, TimeProvider clock)
{
    public async Task<Guid> HandleAsync(CreateUserRequest request, CancellationToken ct)
    {
        var user = User.Create(
            request.Email, hasher.Hash(request.Password), request.FullName, request.Role!.Value, clock.GetUtcNow());
        users.Add(user);
        audit.Record("User.Create", nameof(User), user.Id);
        await unitOfWork.SaveChangesAsync(ct);
        return user.Id;
    }
}

public sealed class UpdateUserHandler(
    IUserRepository users, IPasswordHasher hasher, ICurrentUser currentUser, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid id, UpdateUserRequest request, CancellationToken ct)
    {
        var user = await users.GetAsync(id, ct) ?? throw new NotFoundException(nameof(User), id);
        user.Update(request.Email, request.FullName, request.Role!.Value, request.IsActive!.Value, currentUser.Id);
        if (request.Password is not null)
            user.ChangePassword(hasher.Hash(request.Password));

        audit.Record("User.Update", nameof(User), id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

public sealed class DeleteUserHandler(
    IUserRepository users, ICurrentUser currentUser, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid id, CancellationToken ct)
    {
        var user = await users.GetAsync(id, ct) ?? throw new NotFoundException(nameof(User), id);
        user.EnsureCanBeDeletedBy(currentUser.Id);
        users.Remove(user);
        audit.Record("User.Delete", nameof(User), id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

/// <summary>Creates the first admin when the system has no users yet.</summary>
public sealed class SeedAdminHandler(
    IUserRepository users, IPasswordHasher hasher, IUnitOfWork unitOfWork, TimeProvider clock)
{
    /// <returns>False when there are no users and no credentials were configured.</returns>
    public async Task<bool> HandleAsync(string? email, string? password, CancellationToken ct)
    {
        if (await users.AnyAsync(ct))
            return true;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return false;

        users.Add(User.Create(email, hasher.Hash(password), "Адміністратор", UserRole.Admin, clock.GetUtcNow()));
        await unitOfWork.SaveChangesAsync(ct);
        return true;
    }
}
