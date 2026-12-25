using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Administration;

namespace TrainDrill.Infrastructure.Persistence;

internal sealed class AuditLog(TrainDrillDbContext db, ICurrentUser currentUser, TimeProvider clock) : IAuditLog
{
    public void Record(string action, string entity, Guid? entityId)
    {
        db.AuditLog.Add(new AuditEntry
        {
            UserId = currentUser.Id,
            Action = action,
            Entity = entity,
            EntityId = entityId,
            Time = clock.GetUtcNow()
        });
    }
}
