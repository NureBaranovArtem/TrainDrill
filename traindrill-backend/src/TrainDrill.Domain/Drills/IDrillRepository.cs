namespace TrainDrill.Domain.Drills;

public interface IDrillRepository
{
    Task<Drill?> GetAsync(Guid id, CancellationToken ct);
    void Add(Drill drill);
    void Remove(Drill drill);
}
