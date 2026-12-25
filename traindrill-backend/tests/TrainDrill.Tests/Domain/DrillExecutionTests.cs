using TrainDrill.Domain.Common;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Tests.Domain;

public sealed class DrillExecutionTests
{
    private static readonly Guid GroupA = Guid.NewGuid();
    private static readonly Guid GroupB = Guid.NewGuid();
    private static readonly DateTimeOffset Now = TestData.Now;
    private static readonly DateTimeOffset AfterDeadline = Now.AddSeconds(61);

    private readonly Drill _drill = TestData.Draft(80, GroupA);
    private readonly IReadOnlyList<AlertCommand> _commands;

    public DrillExecutionTests()
    {
        _commands = _drill.Start(TestData.Notifiers(GroupA, 2), Now);
    }

    [Fact]
    public void Start_Draft_CreatesPendingCommands()
    {
        Assert.Equal(DrillStatus.Running, _drill.Status);
        Assert.Equal(Now, _drill.StartedAt);
        Assert.Equal(2, _commands.Count);
        Assert.All(_commands, c => Assert.Equal(AlertCommandStatus.Pending, c.Status));
    }

    [Fact]
    public void Start_GroupWithoutNotifiers_Throws()
    {
        var drill = TestData.Draft(80, GroupA, GroupB);

        Assert.Throws<ConflictException>(() => drill.Start(TestData.Notifiers(GroupA, 2), Now));
        Assert.Equal(DrillStatus.Draft, drill.Status);
    }

    [Fact]
    public void RunningDrill_CannotBeStartedOrChanged()
    {
        Assert.Throws<ConflictException>(() => _drill.Start(TestData.Notifiers(GroupA, 1), Now));
        Assert.Throws<ConflictException>(() => _drill.Update(DrillType.Shelter, [GroupA], 60, 80, null));
        Assert.Throws<ConflictException>(_drill.EnsureDraft);
        Assert.Throws<ConflictException>(_drill.EnsureCompleted);
    }

    [Fact]
    public void Confirm_BeforeDelivery_Throws()
    {
        Assert.Throws<ConflictException>(() => _commands[0].Confirm(_drill, Now, 20, Now));
    }

    [Fact]
    public void Repeats_ChangeNothing()
    {
        var command = _commands[0];

        Assert.True(command.MarkDelivered(_drill, null, Now.AddSeconds(1)));
        Assert.False(command.MarkDelivered(_drill, null, Now.AddSeconds(2)));
        Assert.True(command.Confirm(_drill, null, 20, Now.AddSeconds(3)));
        Assert.False(command.Confirm(_drill, null, 30, AfterDeadline));
        Assert.False(command.MarkDelivered(_drill, null, AfterDeadline));

        Assert.Equal(TimeSpan.FromSeconds(1), command.DeliveryTime);
        Assert.Equal(TimeSpan.FromSeconds(2), command.ReactionTime);
        Assert.Equal(20, command.TemperatureAtConfirm);
    }

    [Fact]
    public void AfterDeadline_CommandsAreRejected()
    {
        _commands[0].MarkDelivered(_drill, null, Now);

        Assert.Throws<ConflictException>(() => _commands[0].Confirm(_drill, null, 20, AfterDeadline));
        Assert.Throws<ConflictException>(() => _commands[1].MarkDelivered(_drill, null, AfterDeadline));
    }

    [Theory]
    [InlineData(5, 5)] // plausible
    [InlineData(12, 12)] // 2 s ahead of the server is still allowed
    [InlineData(13, 10)] // too far ahead
    [InlineData(-1, 10)] // before the drill started
    public void MarkDelivered_DeviceTime_IsUsedOnlyWhenPossible(int deviceSecond, int expectedSecond)
    {
        _commands[0].MarkDelivered(_drill, Now.AddSeconds(deviceSecond), Now.AddSeconds(10));

        Assert.Equal(Now.AddSeconds(expectedSecond), _commands[0].DeliveredAt);
    }

    [Fact]
    public void Confirm_ServerBehindDeliveryTime_ReactionIsNotNegative()
    {
        _commands[0].MarkDelivered(_drill, Now.AddSeconds(12), Now.AddSeconds(10));

        _commands[0].Confirm(_drill, null, 20, Now.AddSeconds(11));

        Assert.Equal(TimeSpan.Zero, _commands[0].ReactionTime);
    }

    [Fact]
    public void MarkDelivered_DeviceTimeWithOffset_IsStoredInUtc()
    {
        _commands[0].MarkDelivered(_drill, Now.ToOffset(TimeSpan.FromHours(2)), Now);

        Assert.Equal(TimeSpan.Zero, _commands[0].DeliveredAt!.Value.Offset);
    }

    [Fact]
    public void Complete_BeforeDeadlineWithUnconfirmed_Throws()
    {
        Assert.False(_drill.CanComplete(_commands, Now.AddSeconds(60)));
        Assert.Throws<ConflictException>(() => _drill.Complete(_commands, Now.AddSeconds(60)));
    }

    [Fact]
    public void Complete_AfterDeadline_TimesOutUnconfirmed()
    {
        _commands[0].MarkDelivered(_drill, null, Now);
        _commands[0].Confirm(_drill, null, 20, Now);

        _drill.Complete(_commands, AfterDeadline);

        Assert.Equal(DrillStatus.Completed, _drill.Status);
        Assert.Equal(AlertCommandStatus.Confirmed, _commands[0].Status);
        Assert.Equal(AlertCommandStatus.TimedOut, _commands[1].Status);
        Assert.False(_drill.Result!.Passed);
        Assert.Equal(50, _drill.Result.ConfirmedPercent);
        Assert.Throws<ConflictException>(() => _drill.Cancel(_commands, AfterDeadline));
    }

    [Fact]
    public void Cancel_Running_ClosesCommandsWithoutResult()
    {
        _drill.Cancel(_commands, Now);

        Assert.Equal(DrillStatus.Cancelled, _drill.Status);
        Assert.Null(_drill.Result);
        Assert.All(_commands, c => Assert.Equal(AlertCommandStatus.Cancelled, c.Status));
        Assert.Throws<ConflictException>(() => _commands[0].MarkDelivered(_drill, null, Now));
    }
}
