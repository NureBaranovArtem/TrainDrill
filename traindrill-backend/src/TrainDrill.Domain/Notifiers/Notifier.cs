using TrainDrill.Domain.Common;

namespace TrainDrill.Domain.Notifiers;

public sealed class Notifier
{
    private Notifier() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Location { get; private set; } = null!;
    public Guid GroupId { get; private set; }
    public string ResponsibleName { get; private set; } = null!;
    public string ResponsiblePhone { get; private set; } = null!;
    public string DeviceKeyHash { get; private set; } = null!;
    public bool IsEnabled { get; private set; }
    public bool RebootRequested { get; private set; }
    public DateTimeOffset? LastSeenAt { get; private set; }
    public double? LastTemperature { get; private set; }

    public static Notifier Register(
        string name,
        string location,
        Guid groupId,
        string responsibleName,
        string responsiblePhone,
        string deviceKeyHash)
    {
        var notifier = new Notifier { Id = Guid.CreateVersion7(), DeviceKeyHash = deviceKeyHash };
        notifier.Update(name, location, groupId, responsibleName, responsiblePhone, isEnabled: true);
        return notifier;
    }

    public void Update(
        string name,
        string location,
        Guid groupId,
        string responsibleName,
        string responsiblePhone,
        bool isEnabled)
    {
        Name = Guard.Required(name, "Name");
        Location = Guard.Required(location, "Location");
        GroupId = groupId;
        ResponsibleName = Guard.Required(responsibleName, "Responsible person's name");
        ResponsiblePhone = Guard.Required(responsiblePhone, "Responsible person's phone");
        IsEnabled = isEnabled;
    }

    public void ReplaceDeviceKey(string deviceKeyHash)
    {
        DeviceKeyHash = deviceKeyHash;
    }

    public DeviceEvent RecordHeartbeat(double temperature, DateTimeOffset now)
    {
        LastSeenAt = now;
        LastTemperature = temperature;
        return DeviceEvent.Heartbeat(Id, temperature, now);
    }

    public DeviceEvent RecordConfirmation(
        Guid drillId,
        double? temperature,
        DateTimeOffset? deviceTime,
        DateTimeOffset now)
    {
        LastTemperature = temperature ?? LastTemperature;
        return DeviceEvent.Confirmed(Id, drillId, temperature, deviceTime, now);
    }

    public bool IsOnline(DateTimeOffset now, TimeSpan timeout)
    {
        return now - LastSeenAt <= timeout;
    }

    public bool IsOverheating(double thresholdCelsius)
    {
        return LastTemperature >= thresholdCelsius;
    }

    public void RequestReboot()
    {
        RebootRequested = true;
    }

    /// <summary>Returns true once per request.</summary>
    public bool TakeRebootRequest()
    {
        var requested = RebootRequested;
        RebootRequested = false;
        return requested;
    }
}
