using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Users;
using TrainDrill.Domain.Users;

namespace TrainDrill.Infrastructure.Persistence.Queries;

internal sealed class UserQueries(TrainDrillDbContext db) : IUserQueries
{
    private static readonly Expression<Func<User, UserDto>> ToDto =
        u => new UserDto(u.Id, u.Email, u.FullName, u.Role, u.IsActive, u.CreatedAt);

    public async Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken ct)
    {
        return await db.Users.AsNoTracking().OrderBy(u => u.Email).Select(ToDto).ToListAsync(ct);
    }

    public Task<UserDto?> GetAsync(Guid id, CancellationToken ct)
    {
        return db.Users.AsNoTracking().Where(u => u.Id == id).Select(ToDto).FirstOrDefaultAsync(ct);
    }
}
