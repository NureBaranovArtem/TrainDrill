using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Drills;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Infrastructure.Persistence.Queries;

internal sealed class DrillQueries(TrainDrillDbContext db) : IDrillQueries
{
    private static readonly Expression<Func<Drill, DrillDto>> ToDto = d => new DrillDto(
        d.Id,
        d.Type,
        d.Status,
        d.Comment,
        d.DeadlineSeconds,
        d.ThresholdPercent,
        d.Groups.Select(g => g.GroupId).ToList(),
        d.CreatedById,
        d.CreatedAt,
        d.StartedAt,
        d.EndedAt);

    public async Task<IReadOnlyList<DrillDto>> ListAsync(DrillStatus? status, CancellationToken ct)
    {
        return await db.Drills.AsNoTracking()
            .Where(d => status == null || d.Status == status)
            .OrderByDescending(d => d.CreatedAt)
            .Select(ToDto)
            .ToListAsync(ct);
    }

    public Task<DrillDto?> GetAsync(Guid id, CancellationToken ct)
    {
        return db.Drills.AsNoTracking().Where(d => d.Id == id).Select(ToDto).FirstOrDefaultAsync(ct);
    }
}
