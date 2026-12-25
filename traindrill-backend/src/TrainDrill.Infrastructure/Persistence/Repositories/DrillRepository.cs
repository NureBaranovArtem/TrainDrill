using Microsoft.EntityFrameworkCore;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Infrastructure.Persistence.Repositories;

internal sealed class DrillRepository(TrainDrillDbContext db) : IDrillRepository
{
    public Task<Drill?> GetAsync(Guid id, CancellationToken ct)
    {
        return db.Drills.FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public Task<bool> AnyRunningInGroupsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken ct)
    {
        return db.Drills.AnyAsync(
            d => d.Status == DrillStatus.Running && d.Groups.Any(g => groupIds.Contains(g.GroupId)),
            ct);
    }

    public async Task<IReadOnlyList<Guid>> GetRunningIdsAsync(CancellationToken ct)
    {
        return await db.Drills.Where(d => d.Status == DrillStatus.Running).Select(d => d.Id).ToListAsync(ct);
    }

    public Task<Guid?> FindCompletedWithoutSummaryAsync(CancellationToken ct)
    {
        return db.Drills
            .Where(d => d.Status == DrillStatus.Completed && d.SummaryText == null)
            .OrderBy(d => d.EndedAt)
            .Select(d => (Guid?)d.Id)
            .FirstOrDefaultAsync(ct);
    }

    public void Add(Drill drill)
    {
        db.Drills.Add(drill);
    }

    public void Remove(Drill drill)
    {
        db.Drills.Remove(drill);
    }
}
