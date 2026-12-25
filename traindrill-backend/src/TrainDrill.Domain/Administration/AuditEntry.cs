namespace TrainDrill.Domain.Administration;

public sealed class AuditEntry
{
    public long Id { get; init; }
    public required Guid UserId { get; init; }
    public required string Action { get; init; }
    public required string Entity { get; init; }

    /// <summary>Null when the action isn't about one record, such as changing the settings.</summary>
    public Guid? EntityId { get; init; }

    public required DateTimeOffset Time { get; init; }
}
