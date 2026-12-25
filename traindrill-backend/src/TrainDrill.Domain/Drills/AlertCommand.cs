using TrainDrill.Domain.Common;

namespace TrainDrill.Domain.Drills;

public enum AlertCommandStatus
{
    Pending,
    Delivered,
    Confirmed,
    TimedOut,
    Cancelled
}

public sealed class AlertCommand
{
    private static readonly TimeSpan MaxClockLead = TimeSpan.FromSeconds(2);

    private AlertCommand() { }

    public Guid Id { get; private set; }
    public Guid DrillId { get; private set; }
    public Guid NotifierId { get; private set; }

    /// <summary>The notifier's group when the drill started, so archived results never change.</summary>
    public Guid GroupId { get; private set; }

    public AlertCommandStatus Status { get; private set; }

    /// <summary>Always equal to the drill's start time.</summary>
    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? DeliveredAt { get; private set; }
    public DateTimeOffset? ConfirmedAt { get; private set; }
    public double? TemperatureAtConfirm { get; private set; }

    public TimeSpan? DeliveryTime => DeliveredAt - CreatedAt;
    public TimeSpan? ReactionTime => ConfirmedAt - DeliveredAt;
    public bool IsActive => Status is AlertCommandStatus.Pending or AlertCommandStatus.Delivered;

    internal static AlertCommand Create(Guid drillId, Guid notifierId, Guid groupId, DateTimeOffset now)
    {
        return new AlertCommand
        {
            Id = Guid.CreateVersion7(),
            DrillId = drillId,
            NotifierId = notifierId,
            GroupId = groupId,
            Status = AlertCommandStatus.Pending,
            CreatedAt = now
        };
    }

    /// <summary>Returns false if the delivery was already recorded.</summary>
    public bool MarkDelivered(Drill drill, DateTimeOffset? deviceTime, DateTimeOffset now)
    {
        if (Status is AlertCommandStatus.Delivered or AlertCommandStatus.Confirmed)
        {
            return false;
        }

        EnsureOpen(drill, now);
        DeliveredAt = ChooseTime(deviceTime, CreatedAt, now);
        Status = AlertCommandStatus.Delivered;
        return true;
    }

    /// <summary>Returns false if the command was already confirmed.</summary>
    public bool Confirm(Drill drill, DateTimeOffset? deviceTime, double? temperature, DateTimeOffset now)
    {
        if (Status == AlertCommandStatus.Confirmed)
        {
            return false;
        }

        EnsureOpen(drill, now);
        if (DeliveredAt is null)
        {
            throw new ConflictException("The alert must be reported as delivered before it is confirmed.");
        }

        ConfirmedAt = ChooseTime(deviceTime, DeliveredAt.Value, now);
        TemperatureAtConfirm = temperature;
        Status = AlertCommandStatus.Confirmed;
        return true;
    }

    internal void TimeOut()
    {
        Close(AlertCommandStatus.TimedOut);
    }

    internal void Cancel()
    {
        Close(AlertCommandStatus.Cancelled);
    }

    private void Close(AlertCommandStatus status)
    {
        if (IsActive)
        {
            Status = status;
        }
    }

    private void EnsureOpen(Drill drill, DateTimeOffset now)
    {
        if (!IsActive || drill.IsPastDeadline(now))
        {
            throw new ConflictException("The alert command is closed.");
        }
    }

    private static DateTimeOffset ChooseTime(
        DateTimeOffset? deviceTime,
        DateTimeOffset previousStep,
        DateTimeOffset now)
    {
        if (deviceTime >= previousStep && deviceTime <= now + MaxClockLead)
        {
            return deviceTime.Value.ToUniversalTime();
        }

        // The previous step may hold a device time slightly ahead of the server's clock.
        return now > previousStep ? now : previousStep;
    }
}
