using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Notifiers;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Infrastructure.Persistence.Queries;

internal sealed class NotifierQueries(TrainDrillDbContext db, ISystemSettings settings, TimeProvider clock)
    : INotifierQueries
{
    public async Task<IReadOnlyList<NotifierDto>> ListAsync(CancellationToken ct)
    {
        var notifiers = await db.Notifiers.AsNoTracking().OrderBy(n => n.Name).ToListAsync(ct);
        var limits = await settings.GetAsync(ct);
        return notifiers.Select(n => ToDto(n, limits)).ToList();
    }

    public async Task<NotifierDto?> GetAsync(Guid id, CancellationToken ct)
    {
        var notifier = await db.Notifiers.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id, ct);
        return notifier is null ? null : ToDto(notifier, await settings.GetAsync(ct));
    }

    private NotifierDto ToDto(Notifier notifier, SystemSettings limits)
    {
        return new NotifierDto(
            notifier.Id,
            notifier.Name,
            notifier.Location,
            notifier.GroupId,
            notifier.ResponsibleName,
            notifier.ResponsiblePhone,
            notifier.IsEnabled,
            notifier.RebootRequested,
            notifier.LastSeenAt,
            notifier.LastTemperature,
            notifier.IsOnline(clock.GetUtcNow(), TimeSpan.FromSeconds(limits.OnlineTimeoutSeconds)),
            notifier.IsOverheating(limits.TemperatureWarningCelsius));
    }
}
