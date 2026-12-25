using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Drills;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Notifiers;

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
        d.EndedAt,
        d.Result,
        d.SummaryText,
        d.SummaryIsFromLlm);

    internal static readonly Expression<Func<DeviceEvent, DeviceEventDto>> ToEventDto = e => new DeviceEventDto(
        e.Id,
        e.NotifierId,
        e.DrillId,
        e.Type,
        e.Temperature,
        e.DeviceTime,
        e.ServerTime);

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

    public async Task<DrillStatusDto?> GetStatusAsync(Guid id, CancellationToken ct)
    {
        var drill = await db.Drills.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);
        if (drill is null)
        {
            return null;
        }

        var rows = await db.AlertCommands.AsNoTracking()
            .Where(c => c.DrillId == id)
            .Join(
                db.Notifiers,
                c => c.NotifierId,
                n => n.Id,
                (c, n) => new { Command = c, n.Name, n.Location })
            .OrderBy(r => r.Name)
            .ToListAsync(ct);
        var groupIds = drill.Groups.Select(g => g.GroupId).ToList();
        var groupNames = await db.Groups
            .Where(g => groupIds.Contains(g.Id))
            .ToDictionaryAsync(g => g.Id, g => g.Name, ct);
        var notifiers = rows.ToLookup(
            r => r.Command.GroupId,
            r => new NotifierStatusDto(
                r.Command.NotifierId,
                r.Name,
                r.Location,
                r.Command.Status,
                r.Command.DeliveredAt,
                r.Command.ConfirmedAt,
                r.Command.TemperatureAtConfirm));
        var commands = rows.Select(r => r.Command).ToList();

        return new DrillStatusDto(
            drill.Id,
            drill.Status,
            drill.StartedAt,
            drill.DeadlineAt,
            drill.EndedAt,
            drill.ThresholdPercent,
            commands.Count,
            commands.Count(c => c.DeliveredAt is not null),
            commands.Count(c => c.Status == AlertCommandStatus.Confirmed),
            DrillEvaluator.EvaluateGroups(commands, drill.ThresholdPercent)
                .Select(g => new GroupStatusDto(
                    g.GroupId,
                    groupNames[g.GroupId],
                    g.Result,
                    notifiers[g.GroupId].ToList()))
                .OrderBy(g => g.Name)
                .ToList());
    }

    public async Task<IReadOnlyList<DeviceEventDto>?> GetEventsAsync(Guid id, CancellationToken ct)
    {
        var drill = await db.Drills
            .Where(d => d.Id == id)
            .Select(d => new { d.StartedAt, d.EndedAt })
            .FirstOrDefaultAsync(ct);
        if (drill is null)
        {
            return null;
        }

        var notifierIds = db.AlertCommands.Where(c => c.DrillId == id).Select(c => c.NotifierId);
        return await db.DeviceEvents.AsNoTracking()
            .Where(e => e.DrillId == id
                || (e.Type == DeviceEventType.Heartbeat
                    && notifierIds.Contains(e.NotifierId)
                    && e.ServerTime >= drill.StartedAt
                    && (drill.EndedAt == null || e.ServerTime <= drill.EndedAt)))
            .OrderBy(e => e.Id)
            .Select(ToEventDto)
            .ToListAsync(ct);
    }
}
