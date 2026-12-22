using Microsoft.EntityFrameworkCore;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Infrastructure.Persistence.Repositories;

internal sealed class DrillRepository(TrainDrillDbContext db) : IDrillRepository
{
    public Task<Drill?> GetAsync(Guid id, CancellationToken ct)
    {
        return db.Drills.FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public void Add(Drill drill)
    {
        db.Drills.Add(drill);
    }

    public void Remove(Drill drill)
    {
        db.Drills.Remove(drill);
    }
}
