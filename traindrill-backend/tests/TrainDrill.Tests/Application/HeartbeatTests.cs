using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Devices;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Tests.Application;

public sealed class HeartbeatTests
{
    private readonly FakeNotifiers _notifiers = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 18, 12, 0, 0, TimeSpan.Zero));
    private readonly HeartbeatHandler _handler;

    public HeartbeatTests()
    {
        _handler = new HeartbeatHandler(_notifiers, _unitOfWork, _clock, NullLogger<HeartbeatHandler>.Instance);
    }

    [Fact]
    public async Task Handle_KnownNotifier_UpdatesItAndLogsEvent()
    {
        var notifier = Notifier.Register("N1", "Room 1", Guid.NewGuid(), "Person", "+380000000000", "hash");
        _notifiers.Add(notifier);

        await _handler.HandleAsync(
            notifier.Id,
            new HeartbeatRequest(21.5, -60, 10, "1.0"),
            TestContext.Current.CancellationToken);

        Assert.Equal(_clock.GetUtcNow(), notifier.LastSeenAt);
        Assert.Equal(21.5, notifier.LastTemperature);
        Assert.Equal(DeviceEventType.Heartbeat, Assert.Single(_notifiers.Events).Type);
        Assert.Equal(1, _unitOfWork.Saves);
    }

    [Fact]
    public async Task Handle_UnknownNotifier_Throws()
    {
        var request = new HeartbeatRequest(21.5, null, null, null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(Guid.NewGuid(), request, TestContext.Current.CancellationToken));
    }
}
