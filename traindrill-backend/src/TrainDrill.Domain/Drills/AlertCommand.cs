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
    private AlertCommand() { }

    public Guid Id { get; private set; }
    public Guid DrillId { get; private set; }
    public Guid NotifierId { get; private set; }

    /// <summary>The notifier's group when the drill started, so archived results never change.</summary>
    public Guid GroupId { get; private set; }

    public AlertCommandStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? DeliveredAt { get; private set; }
    public DateTimeOffset? ConfirmedAt { get; private set; }
    public double? TemperatureAtConfirm { get; private set; }
}
