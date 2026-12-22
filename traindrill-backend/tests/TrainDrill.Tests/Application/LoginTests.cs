using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Auth;
using TrainDrill.Domain.Users;

namespace TrainDrill.Tests.Application;

public sealed class LoginTests
{
    private readonly FakeUsers _users = new();
    private readonly LoginHandler _handler;
    private readonly User _user = User.Create(
        "user@example.com",
        "hash:secret",
        "User",
        UserRole.Organizer,
        DateTimeOffset.UnixEpoch);

    public LoginTests()
    {
        _users.Add(_user);
        _handler = new LoginHandler(_users, new FakeHasher(), new FakeTokens());
    }

    [Fact]
    public async Task Handle_CorrectPassword_ReturnsToken()
    {
        var request = new LoginRequest("USER@example.com", "secret");

        var response = await _handler.HandleAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal("token", response.AccessToken);
    }

    [Theory]
    [InlineData("user@example.com", "wrong")]
    [InlineData("nobody@example.com", "secret")]
    public async Task Handle_WrongCredentials_Throws(string email, string password)
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _handler.HandleAsync(new LoginRequest(email, password), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Handle_DisabledUser_Throws()
    {
        _user.Update(_user.Email, _user.FullName, _user.Role, isActive: false, changedBy: Guid.NewGuid());
        var request = new LoginRequest("user@example.com", "secret");

        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => _handler.HandleAsync(request, TestContext.Current.CancellationToken));
    }
}
