namespace TrainDrill.Domain.Administration;

/// <summary>Append-only record of a change made by an admin or organiser.</summary>
public sealed class AuditEntry
{
    public long Id { get; init; }
    public required Guid UserId { get; init; }
    public required string Action { get; init; }
    public required string Entity { get; init; }
    public required Guid EntityId { get; init; }
    public required DateTimeOffset Time { get; init; }
}
