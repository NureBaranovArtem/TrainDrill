using Microsoft.EntityFrameworkCore;
using TrainDrill.Domain.Users;

namespace TrainDrill.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(TrainDrillDbContext db) : IUserRepository
{
    public Task<User?> GetAsync(Guid id, CancellationToken ct)
    {
        return db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken ct)
    {
        return db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);
    }

    public Task<bool> AnyAsync(CancellationToken ct)
    {
        return db.Users.AnyAsync(ct);
    }

    public void Add(User user)
    {
        db.Users.Add(user);
    }

    public void Remove(User user)
    {
        db.Users.Remove(user);
    }
}
