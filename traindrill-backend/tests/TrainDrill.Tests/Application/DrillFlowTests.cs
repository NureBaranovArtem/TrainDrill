using Microsoft.Extensions.Time.Testing;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Devices;
using TrainDrill.Application.Drills;
using TrainDrill.Domain.Common;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Tests.Application;

public sealed class DrillFlowTests
{
    private readonly FakeDrills _drills = new();
    private readonly FakeNotifiers _notifiers = new();
    private readonly FakeAlertCommands _commands = new();
    private readonly FakeAuditLog _audit = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeTimeProvider _clock = new(TestData.Now);
    private readonly Guid _groupId = Guid.NewGuid();
    private readonly Notifier _notifier;
    private readonly Drill _drill;

    public DrillFlowTests()
    {
        _notifier = TestData.Notifier(_groupId);
        _notifiers.Add(_notifier);
        _drill = TestData.Draft(80, _groupId);
        _drills.Add(_drill);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private Task StartAsync(Guid drillId)
    {
        return new StartDrillHandler(_drills, _notifiers, _commands, _audit, _unitOfWork, _clock)
            .HandleAsync(drillId, Ct);
    }

    private Task<DeviceCommandResponse> PollAsync()
    {
        return new GetDeviceCommandHandler(_notifiers, _drills, _commands, _unitOfWork, _clock)
            .HandleAsync(_notifier.Id, Ct);
    }

    private Task DeliverAsync(Guid notifierId, Guid commandId)
    {
        return new ReportDeliveredHandler(_notifiers, _drills, _commands, _unitOfWork, _clock)
            .HandleAsync(notifierId, commandId, new DeliveredRequest(null), Ct);
    }

    private Task ConfirmAsync(Guid commandId)
    {
        return new ConfirmAlertHandler(_notifiers, _drills, _commands, _unitOfWork, _clock)
            .HandleAsync(_notifier.Id, commandId, new ConfirmRequest(null, 22), Ct);
    }

    private Task<bool> CompleteAsync()
    {
        return new CompleteDrillHandler(_drills, _commands, _unitOfWork, _clock).HandleAsync(_drill.Id, Ct);
    }

    [Fact]
    public async Task Start_SkipsDisabledNotifiers_AndIsAudited()
    {
        var disabled = TestData.Notifier(_groupId);
        disabled.Update("N", "Room", _groupId, "Person", "+380000000000", isEnabled: false);
        _notifiers.Add(disabled);

        await StartAsync(_drill.Id);

        Assert.Equal(_notifier.Id, Assert.Single(_commands.Items).NotifierId);
        Assert.Equal(["Drill.Start"], _audit.Actions);
        Assert.Equal(1, _unitOfWork.Saves);
    }

    [Fact]
    public async Task Start_GroupInRunningDrill_Throws()
    {
        var second = TestData.Draft(80, _groupId, Guid.NewGuid());
        _drills.Add(second);
        await StartAsync(_drill.Id);

        await Assert.ThrowsAsync<ConflictException>(() => StartAsync(second.Id));
    }

    [Fact]
    public async Task Poll_FollowsTheDrill()
    {
        Assert.Equal(DeviceCommandKind.Idle, (await PollAsync()).Kind);
        await StartAsync(_drill.Id);

        var alert = await PollAsync();
        Assert.Equal((DeviceCommandKind.Alert, DrillType.Evacuation), (alert.Kind, alert.DrillType!.Value));

        _clock.Advance(TimeSpan.FromSeconds(61));
        Assert.Equal(DeviceCommandKind.Idle, (await PollAsync()).Kind);
    }

    [Fact]
    public async Task Poll_RebootRequested_IsReturnedOnceAfterTheDrill()
    {
        await StartAsync(_drill.Id);
        _notifier.RequestReboot();

        Assert.Equal(DeviceCommandKind.Alert, (await PollAsync()).Kind);
        _clock.Advance(TimeSpan.FromSeconds(61));
        Assert.Equal(DeviceCommandKind.Reboot, (await PollAsync()).Kind);
        Assert.Equal(DeviceCommandKind.Idle, (await PollAsync()).Kind);
    }

    [Fact]
    public async Task Confirm_Twice_LogsOneEvent()
    {
        await StartAsync(_drill.Id);
        var commandId = _commands.Items[0].Id;
        await DeliverAsync(_notifier.Id, commandId);

        await ConfirmAsync(commandId);
        await ConfirmAsync(commandId);

        Assert.Equal(
            [DeviceEventType.Delivered, DeviceEventType.Confirmed],
            _notifiers.Events.Select(e => e.Type));
        Assert.Equal(22, _notifier.LastTemperature);
    }

    [Fact]
    public async Task Deliver_AnotherNotifiersCommand_IsNotFound()
    {
        await StartAsync(_drill.Id);

        await Assert.ThrowsAsync<NotFoundException>(() => DeliverAsync(Guid.NewGuid(), _commands.Items[0].Id));
    }

    [Fact]
    public async Task Complete_OnlyWhenDue()
    {
        await StartAsync(_drill.Id);
        Assert.False(await CompleteAsync());

        await DeliverAsync(_notifier.Id, _commands.Items[0].Id);
        await ConfirmAsync(_commands.Items[0].Id);

        Assert.True(await CompleteAsync());
        Assert.True(_drill.Result!.Passed);
        Assert.False(await CompleteAsync());
    }
}
