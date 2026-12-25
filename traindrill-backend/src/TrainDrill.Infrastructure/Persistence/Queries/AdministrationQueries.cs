using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Administration;
using TrainDrill.Application.Drills;
using TrainDrill.Application.Groups;
using TrainDrill.Application.Notifiers;
using TrainDrill.Application.Users;

namespace TrainDrill.Infrastructure.Persistence.Queries;

internal sealed class AdministrationQueries(
    TrainDrillDbContext db,
    ISystemSettings settings,
    IUserQueries users,
    IGroupQueries groups,
    INotifierQueries notifiers,
    IDrillQueries drills,
    TimeProvider clock) : IAdministrationQueries
{
    public async Task<IReadOnlyList<AuditEntryDto>> GetAuditLogAsync(int? limit, CancellationToken ct)
    {
        var entries = db.AuditLog.AsNoTracking()
            .Join(
                db.Users,
                e => e.UserId,
                u => u.Id,
                (e, u) => new { Entry = e, u.Email })
            .OrderByDescending(r => r.Entry.Id)
            .Select(r => new AuditEntryDto(
                r.Entry.Id,
                r.Entry.UserId,
                r.Email,
                r.Entry.Action,
                r.Entry.Entity,
                r.Entry.EntityId,
                r.Entry.Time));
        return await (limit is null ? entries : entries.Take(limit.Value)).ToListAsync(ct);
    }

    public async Task<DataExport> ExportAsync(CancellationToken ct)
    {
        return new DataExport(
            clock.GetUtcNow(),
            await settings.GetAsync(ct),
            await users.ListAsync(ct),
            await groups.ListAsync(ct),
            await notifiers.ListAsync(ct),
            await drills.ListAsync(null, ct),
            await db.AlertCommands.AsNoTracking()
                .OrderBy(c => c.CreatedAt)
                .Select(c => new AlertCommandDto(
                    c.Id,
                    c.DrillId,
                    c.NotifierId,
                    c.GroupId,
                    c.Status,
                    c.CreatedAt,
                    c.DeliveredAt,
                    c.ConfirmedAt,
                    c.TemperatureAtConfirm))
                .ToListAsync(ct),
            await GetAuditLogAsync(null, ct),
            db.DeviceEvents.AsNoTracking()
                .OrderBy(e => e.Id)
                .Select(DrillQueries.ToEventDto)
                .AsAsyncEnumerable());
    }
}
