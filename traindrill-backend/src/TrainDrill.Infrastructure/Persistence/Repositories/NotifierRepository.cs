using Microsoft.EntityFrameworkCore;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Infrastructure.Persistence.Repositories;

internal sealed class NotifierRepository(TrainDrillDbContext db) : INotifierRepository
{
    public Task<Notifier?> GetAsync(Guid id, CancellationToken ct)
    {
        return db.Notifiers.FirstOrDefaultAsync(n => n.Id == id, ct);
    }

    public Task<Guid?> FindIdByKeyHashAsync(string deviceKeyHash, CancellationToken ct)
    {
        return db.Notifiers
            .Where(n => n.DeviceKeyHash == deviceKeyHash)
            .Select(n => (Guid?)n.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<Notifier>> GetEnabledInGroupsAsync(
        IReadOnlyCollection<Guid> groupIds,
        CancellationToken ct)
    {
        return await db.Notifiers.Where(n => n.IsEnabled && groupIds.Contains(n.GroupId)).ToListAsync(ct);
    }

    public void Add(Notifier notifier)
    {
        db.Notifiers.Add(notifier);
    }

    public void Remove(Notifier notifier)
    {
        db.Notifiers.Remove(notifier);
    }

    public void AddEvent(DeviceEvent deviceEvent)
    {
        db.DeviceEvents.Add(deviceEvent);
    }
}
