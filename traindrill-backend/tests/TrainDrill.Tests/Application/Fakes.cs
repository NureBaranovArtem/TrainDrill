using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Auth;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Notifiers;
using TrainDrill.Domain.Users;

namespace TrainDrill.Tests.Application;

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int Saves { get; private set; }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        Saves++;
        return Task.CompletedTask;
    }
}

internal sealed class FakeUsers : IUserRepository
{
    public List<User> Items { get; } = [];

    public Task<User?> GetAsync(Guid id, CancellationToken ct)
    {
        return Task.FromResult(Items.Find(u => u.Id == id));
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct)
    {
        return Task.FromResult(Items.Find(u => u.Email == email));
    }

    public Task<bool> AnyAsync(CancellationToken ct)
    {
        return Task.FromResult(Items.Count > 0);
    }

    public void Add(User user)
    {
        Items.Add(user);
    }

    public void Remove(User user)
    {
        Items.Remove(user);
    }
}

internal sealed class FakeNotifiers : INotifierRepository
{
    public List<Notifier> Items { get; } = [];
    public List<DeviceEvent> Events { get; } = [];

    public Task<Notifier?> GetAsync(Guid id, CancellationToken ct)
    {
        return Task.FromResult(Items.Find(n => n.Id == id));
    }

    public Task<Guid?> FindIdByKeyHashAsync(string hash, CancellationToken ct)
    {
        return Task.FromResult(Items.Find(n => n.DeviceKeyHash == hash)?.Id);
    }

    public Task<IReadOnlyList<Notifier>> GetEnabledInGroupsAsync(
        IReadOnlyCollection<Guid> groupIds,
        CancellationToken ct)
    {
        return Task.FromResult<IReadOnlyList<Notifier>>(
            Items.Where(n => n.IsEnabled && groupIds.Contains(n.GroupId)).ToList());
    }

    public void Add(Notifier notifier)
    {
        Items.Add(notifier);
    }

    public void Remove(Notifier notifier)
    {
        Items.Remove(notifier);
    }

    public void AddEvent(DeviceEvent deviceEvent)
    {
        Events.Add(deviceEvent);
    }
}

internal sealed class FakeDrills : IDrillRepository
{
    public List<Drill> Items { get; } = [];

    public Task<Drill?> GetAsync(Guid id, CancellationToken ct)
    {
        return Task.FromResult(Items.Find(d => d.Id == id));
    }

    public Task<bool> AnyRunningInGroupsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken ct)
    {
        return Task.FromResult(
            Items.Any(d => d.Status == DrillStatus.Running && d.Groups.Any(g => groupIds.Contains(g.GroupId))));
    }

    public Task<IReadOnlyList<Guid>> GetRunningIdsAsync(CancellationToken ct)
    {
        return Task.FromResult<IReadOnlyList<Guid>>(
            Items.Where(d => d.Status == DrillStatus.Running).Select(d => d.Id).ToList());
    }

    public Task<Guid?> FindCompletedWithoutSummaryAsync(CancellationToken ct)
    {
        return Task.FromResult(
            Items.Find(d => d.Status == DrillStatus.Completed && d.SummaryText is null)?.Id);
    }

    public void Add(Drill drill)
    {
        Items.Add(drill);
    }

    public void Remove(Drill drill)
    {
        Items.Remove(drill);
    }
}

internal sealed class FakeAlertCommands : IAlertCommandRepository
{
    public List<AlertCommand> Items { get; } = [];

    public Task<AlertCommand?> GetAsync(Guid id, CancellationToken ct)
    {
        return Task.FromResult(Items.Find(c => c.Id == id));
    }

    public Task<AlertCommand?> GetActiveForNotifierAsync(Guid notifierId, CancellationToken ct)
    {
        return Task.FromResult(Items.Find(c => c.NotifierId == notifierId && c.IsActive));
    }

    public Task<IReadOnlyList<AlertCommand>> GetByDrillAsync(Guid drillId, CancellationToken ct)
    {
        return Task.FromResult<IReadOnlyList<AlertCommand>>(Items.Where(c => c.DrillId == drillId).ToList());
    }

    public void AddRange(IEnumerable<AlertCommand> commands)
    {
        Items.AddRange(commands);
    }
}

internal sealed class FakeAuditLog : IAuditLog
{
    public List<string> Actions { get; } = [];

    public void Record(string action, string entity, Guid? entityId)
    {
        Actions.Add(action);
    }
}

internal sealed class FakeHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return "hash:" + password;
    }

    public bool Verify(string passwordHash, string password)
    {
        return passwordHash == Hash(password);
    }
}

internal sealed class FakeTokens : ITokenIssuer
{
    public AccessToken Issue(User user)
    {
        return new("token", DateTimeOffset.UnixEpoch);
    }
}
