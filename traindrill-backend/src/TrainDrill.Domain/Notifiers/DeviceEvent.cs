namespace TrainDrill.Domain.Notifiers;

public enum DeviceEventType
{
    Heartbeat,
    Delivered,
    Confirmed
}

/// <summary>Append-only record of something a notifier reported.</summary>
public sealed class DeviceEvent
{
    private DeviceEvent() { }

    public long Id { get; private set; }
    public Guid NotifierId { get; private set; }
    public Guid? DrillId { get; private set; }
    public DeviceEventType Type { get; private set; }
    public double? Temperature { get; private set; }
    public DateTimeOffset? DeviceTime { get; private set; }
    public DateTimeOffset ServerTime { get; private set; }

    public static DeviceEvent Heartbeat(Guid notifierId, double temperature, DateTimeOffset now) => new()
    {
        NotifierId = notifierId,
        Type = DeviceEventType.Heartbeat,
        Temperature = temperature,
        ServerTime = now
    };
}
