using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Auth;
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
