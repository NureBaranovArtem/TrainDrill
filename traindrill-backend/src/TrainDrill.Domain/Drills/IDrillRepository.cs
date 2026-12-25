namespace TrainDrill.Domain.Drills;

public interface IDrillRepository
{
    Task<Drill?> GetAsync(Guid id, CancellationToken ct);
    Task<bool> AnyRunningInGroupsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken ct);
    Task<IReadOnlyList<Guid>> GetRunningIdsAsync(CancellationToken ct);
    Task<Guid?> FindCompletedWithoutSummaryAsync(CancellationToken ct);
    void Add(Drill drill);
    void Remove(Drill drill);
}
