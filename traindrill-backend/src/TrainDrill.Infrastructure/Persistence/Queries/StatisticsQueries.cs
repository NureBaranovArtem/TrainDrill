using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Statistics;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Infrastructure.Persistence.Queries;

internal sealed class StatisticsQueries(TrainDrillDbContext db) : IStatisticsQueries
{
    public async Task<GroupStatisticsDto?> GetGroupAsync(
        Guid groupId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken ct)
    {
        var name = await db.Groups.Where(g => g.Id == groupId).Select(g => g.Name).FirstOrDefaultAsync(ct);
        if (name is null)
        {
            return null;
        }

        DateTimeOffset? start = from is null ? null : KyivTime.StartOfDayUtc(from.Value);
        DateTimeOffset? end = to is null ? null : KyivTime.StartOfDayUtc(to.Value.AddDays(1));
        var rows = await db.AlertCommands.AsNoTracking()
            .Where(c => c.GroupId == groupId)
            .Join(
                db.Drills.Where(d => d.Status == DrillStatus.Completed
                    && (start == null || d.StartedAt >= start)
                    && (end == null || d.StartedAt < end)),
                c => c.DrillId,
                d => d.Id,
                (c, d) => new { Command = c, d.Type, d.ThresholdPercent, d.StartedAt })
            .ToListAsync(ct);

        var drills = rows
            .GroupBy(r => r.Command.DrillId)
            .Select(g => new GroupDrillDto(
                g.Key,
                g.First().Type,
                g.First().StartedAt!.Value,
                DrillEvaluator.Evaluate(g.Select(r => r.Command).ToList(), g.First().ThresholdPercent)))
            .OrderBy(d => d.StartedAt)
            .ToList();
        var commands = rows.Select(r => r.Command).ToList();
        var passed = drills.Count(d => d.Result.Passed);
        var confirmed = drills.Sum(d => d.Result.Confirmed);

        return new GroupStatisticsDto(
            groupId,
            name,
            from,
            to,
            drills.Count,
            passed,
            DrillEvaluator.Percent(passed, drills.Count),
            commands.Count,
            confirmed,
            DrillEvaluator.Percent(confirmed, commands.Count),
            DrillEvaluator.MeasureDelivery(commands),
            DrillEvaluator.MeasureReaction(commands),
            drills);
    }
}
