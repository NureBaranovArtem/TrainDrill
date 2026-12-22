using Microsoft.EntityFrameworkCore;
using TrainDrill.Domain.Groups;

namespace TrainDrill.Infrastructure.Persistence.Repositories;

internal sealed class GroupRepository(TrainDrillDbContext db) : IGroupRepository
{
    public Task<Group?> GetAsync(Guid id, CancellationToken ct)
    {
        return db.Groups.FirstOrDefaultAsync(g => g.Id == id, ct);
    }

    public void Add(Group group)
    {
        db.Groups.Add(group);
    }

    public void Remove(Group group)
    {
        db.Groups.Remove(group);
    }
}
