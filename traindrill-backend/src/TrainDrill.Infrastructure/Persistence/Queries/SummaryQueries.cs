using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Summaries;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Infrastructure.Persistence.Queries;

internal sealed class SummaryQueries(TrainDrillDbContext db) : ISummaryQueries
{
    public async Task<SummaryFacts> GetFactsAsync(Guid drillId, CancellationToken ct)
    {
        var drill = await db.Drills.AsNoTracking().FirstAsync(d => d.Id == drillId, ct);
        var commands = await db.AlertCommands.AsNoTracking().Where(c => c.DrillId == drillId).ToListAsync(ct);
        var groupIds = drill.Groups.Select(g => g.GroupId).ToList();
        var names = await db.Groups
            .Where(g => groupIds.Contains(g.Id))
            .ToDictionaryAsync(g => g.Id, g => g.Name, ct);
        var previous = await db.Drills.AsNoTracking()
            .Where(d => d.Status == DrillStatus.Completed
                && d.StartedAt < drill.StartedAt
                && d.Groups.Count == groupIds.Count
                && d.Groups.All(g => groupIds.Contains(g.GroupId)))
            .OrderByDescending(d => d.StartedAt)
            .FirstOrDefaultAsync(ct);

        return new SummaryFacts(
            drill.Type,
            KyivTime.FromUtc(drill.StartedAt!.Value),
            drill.DeadlineSeconds,
            drill.ThresholdPercent,
            drill.Result!,
            commands.Count(c => c.DeliveredAt is null),
            DrillEvaluator.EvaluateGroups(commands, drill.ThresholdPercent)
                .Select(g => new GroupFacts(names[g.GroupId], g.Result))
                .OrderBy(g => g.Name)
                .ToList(),
            previous is null
                ? null
                : new PreviousDrillFacts(
                    previous.Type,
                    KyivTime.FromUtc(previous.StartedAt!.Value),
                    previous.Result!));
    }
}
