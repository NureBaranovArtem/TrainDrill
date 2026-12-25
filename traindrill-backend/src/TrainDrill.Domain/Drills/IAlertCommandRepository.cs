namespace TrainDrill.Domain.Drills;

public interface IAlertCommandRepository
{
    Task<AlertCommand?> GetAsync(Guid id, CancellationToken ct);
    Task<AlertCommand?> GetActiveForNotifierAsync(Guid notifierId, CancellationToken ct);
    Task<IReadOnlyList<AlertCommand>> GetByDrillAsync(Guid drillId, CancellationToken ct);
    void AddRange(IEnumerable<AlertCommand> commands);
}
