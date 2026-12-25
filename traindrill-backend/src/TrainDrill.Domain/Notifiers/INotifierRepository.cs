namespace TrainDrill.Domain.Notifiers;

public interface INotifierRepository
{
    Task<Notifier?> GetAsync(Guid id, CancellationToken ct);
    Task<Guid?> FindIdByKeyHashAsync(string deviceKeyHash, CancellationToken ct);
    Task<IReadOnlyList<Notifier>> GetEnabledInGroupsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken ct);
    void Add(Notifier notifier);
    void Remove(Notifier notifier);
    void AddEvent(DeviceEvent deviceEvent);
}
