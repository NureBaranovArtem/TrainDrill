using TrainDrill.Domain.Common;
using TrainDrill.Domain.Users;

namespace TrainDrill.Tests.Domain;

public sealed class UserTests
{
    private readonly User _admin = User.Create(
        " Admin@Example.com ",
        "hash",
        "Admin",
        UserRole.Admin,
        DateTimeOffset.UnixEpoch);

    [Fact]
    public void Create_MixedCaseEmail_IsNormalized()
    {
        Assert.Equal("admin@example.com", _admin.Email);
    }

    [Theory]
    [InlineData(UserRole.Admin, false)]
    [InlineData(UserRole.Organizer, true)]
    public void Update_OwnRoleOrActivity_Throws(UserRole role, bool isActive)
    {
        Assert.Throws<ConflictException>(() => _admin.Update("admin@example.com", "Admin", role, isActive, _admin.Id));
    }

    [Fact]
    public void Update_ByAnotherAdmin_CanDisable()
    {
        _admin.Update("admin@example.com", "Admin", UserRole.Organizer, false, Guid.NewGuid());

        Assert.False(_admin.IsActive);
        Assert.Equal(UserRole.Organizer, _admin.Role);
    }

    [Fact]
    public void EnsureCanBeDeletedBy_Self_Throws()
    {
        Assert.Throws<ConflictException>(() => _admin.EnsureCanBeDeletedBy(_admin.Id));
    }
}
