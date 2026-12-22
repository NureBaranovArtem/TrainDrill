using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Notifiers;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Infrastructure.Persistence.Queries;

internal sealed class NotifierQueries(TrainDrillDbContext db) : INotifierQueries
{
    private static readonly Expression<Func<Notifier, NotifierDto>> ToDto = n => new NotifierDto(
        n.Id,
        n.Name,
        n.Location,
        n.GroupId,
        n.ResponsibleName,
        n.ResponsiblePhone,
        n.IsEnabled,
        n.LastSeenAt,
        n.LastTemperature);

    public async Task<IReadOnlyList<NotifierDto>> ListAsync(CancellationToken ct)
    {
        return await db.Notifiers.AsNoTracking().OrderBy(n => n.Name).Select(ToDto).ToListAsync(ct);
    }

    public Task<NotifierDto?> GetAsync(Guid id, CancellationToken ct)
    {
        return db.Notifiers.AsNoTracking().Where(n => n.Id == id).Select(ToDto).FirstOrDefaultAsync(ct);
    }
}
