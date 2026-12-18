namespace TrainDrill.Domain.Groups;

public interface IGroupRepository
{
    Task<Group?> GetAsync(Guid id, CancellationToken ct);
    void Add(Group group);
    void Remove(Group group);
}
