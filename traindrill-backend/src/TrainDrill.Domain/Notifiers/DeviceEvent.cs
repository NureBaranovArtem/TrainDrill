namespace TrainDrill.Domain.Notifiers;

public enum DeviceEventType
{
    Heartbeat,
    Delivered,
    Confirmed
}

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

    public static DeviceEvent Heartbeat(Guid notifierId, double temperature, DateTimeOffset now)
    {
        return new DeviceEvent
        {
            NotifierId = notifierId,
            Type = DeviceEventType.Heartbeat,
            Temperature = temperature,
            ServerTime = now
        };
    }

    public static DeviceEvent Delivered(
        Guid notifierId,
        Guid drillId,
        DateTimeOffset? deviceTime,
        DateTimeOffset now)
    {
        return new DeviceEvent
        {
            NotifierId = notifierId,
            DrillId = drillId,
            Type = DeviceEventType.Delivered,
            DeviceTime = deviceTime?.ToUniversalTime(),
            ServerTime = now
        };
    }

    public static DeviceEvent Confirmed(
        Guid notifierId,
        Guid drillId,
        double? temperature,
        DateTimeOffset? deviceTime,
        DateTimeOffset now)
    {
        return new DeviceEvent
        {
            NotifierId = notifierId,
            DrillId = drillId,
            Type = DeviceEventType.Confirmed,
            Temperature = temperature,
            DeviceTime = deviceTime?.ToUniversalTime(),
            ServerTime = now
        };
    }
}
