namespace TrainDrill.Domain.Users;

public interface IUserRepository
{
    Task<User?> GetAsync(Guid id, CancellationToken ct);
    Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken ct);
    Task<bool> AnyAsync(CancellationToken ct);
    void Add(User user);
    void Remove(User user);
}
