using Microsoft.EntityFrameworkCore;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Infrastructure.Persistence.Repositories;

internal sealed class AlertCommandRepository(TrainDrillDbContext db) : IAlertCommandRepository
{
    public Task<AlertCommand?> GetAsync(Guid id, CancellationToken ct)
    {
        return db.AlertCommands.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public Task<AlertCommand?> GetActiveForNotifierAsync(Guid notifierId, CancellationToken ct)
    {
        return db.AlertCommands.FirstOrDefaultAsync(
            c => c.NotifierId == notifierId
                && (c.Status == AlertCommandStatus.Pending || c.Status == AlertCommandStatus.Delivered),
            ct);
    }

    public async Task<IReadOnlyList<AlertCommand>> GetByDrillAsync(Guid drillId, CancellationToken ct)
    {
        return await db.AlertCommands.Where(c => c.DrillId == drillId).ToListAsync(ct);
    }

    public void AddRange(IEnumerable<AlertCommand> commands)
    {
        db.AlertCommands.AddRange(commands);
    }
}
