using Microsoft.Extensions.Time.Testing;
using TrainDrill.Application.Users;
using TrainDrill.Domain.Users;

namespace TrainDrill.Tests.Application;

public sealed class SeedAdminTests
{
    private readonly FakeUsers _users = new();
    private readonly SeedAdminHandler _handler;

    public SeedAdminTests()
    {
        _handler = new SeedAdminHandler(_users, new FakeHasher(), new FakeUnitOfWork(), new FakeTimeProvider());
    }

    [Fact]
    public async Task Handle_RunTwice_CreatesOneAdmin()
    {
        Assert.True(await _handler.HandleAsync("admin@example.com", "password", TestContext.Current.CancellationToken));
        Assert.True(await _handler.HandleAsync("other@example.com", "password", TestContext.Current.CancellationToken));

        Assert.Equal(UserRole.Admin, Assert.Single(_users.Items).Role);
    }

    [Fact]
    public async Task Handle_NoCredentials_ReturnsFalse()
    {
        Assert.False(await _handler.HandleAsync(null, null, TestContext.Current.CancellationToken));
        Assert.Empty(_users.Items);
    }
}
