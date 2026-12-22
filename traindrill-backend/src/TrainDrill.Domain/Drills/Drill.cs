using TrainDrill.Domain.Common;

namespace TrainDrill.Domain.Drills;

public enum DrillType
{
    Evacuation,
    Shelter,
    CommunicationCheck
}

public enum DrillStatus
{
    Draft,
    Running,
    Completed,
    Cancelled
}

public sealed class Drill
{
    private readonly List<DrillGroup> _groups = [];

    private Drill() { }

    public Guid Id { get; private set; }
    public DrillType Type { get; private set; }
    public DrillStatus Status { get; private set; }
    public string? Comment { get; private set; }
    public int DeadlineSeconds { get; private set; }
    public int ThresholdPercent { get; private set; }
    public Guid CreatedById { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? EndedAt { get; private set; }
    public DrillResult? Result { get; private set; }
    public string? SummaryText { get; private set; }
    public bool? SummaryIsFromLlm { get; private set; }
    public IReadOnlyCollection<DrillGroup> Groups => _groups;

    public static Drill Create(
        DrillType type,
        IReadOnlyCollection<Guid> groupIds,
        int deadlineSeconds,
        int thresholdPercent,
        string? comment,
        Guid createdById,
        DateTimeOffset now)
    {
        var drill = new Drill
        {
            Id = Guid.CreateVersion7(),
            Status = DrillStatus.Draft,
            CreatedById = createdById,
            CreatedAt = now
        };
        drill.Update(type, groupIds, deadlineSeconds, thresholdPercent, comment);
        return drill;
    }

    public void Update(
        DrillType type,
        IReadOnlyCollection<Guid> groupIds,
        int deadlineSeconds,
        int thresholdPercent,
        string? comment)
    {
        EnsureDraft();
        if (groupIds.Count == 0)
        {
            throw new InvalidValueException("Select at least one group.");
        }

        DeadlineSeconds = Guard.InRange(deadlineSeconds, 60, 900, "Deadline");
        ThresholdPercent = Guard.InRange(thresholdPercent, 1, 100, "Threshold");
        Type = type;
        Comment = comment;

        _groups.RemoveAll(g => !groupIds.Contains(g.GroupId));
        var newGroupIds = groupIds.Distinct().Except(_groups.Select(g => g.GroupId)).ToList();
        _groups.AddRange(newGroupIds.Select(id => new DrillGroup(id)));
    }

    public void EnsureDraft()
    {
        if (Status != DrillStatus.Draft)
        {
            throw new ConflictException("Only a draft drill can be changed or deleted.");
        }
    }
}

public sealed record DrillGroup(Guid GroupId);

public sealed record DrillResult(
    bool Passed,
    int Total,
    int Confirmed,
    double ConfirmedPercent,
    int? AvgDeliveryMs,
    int? MinDeliveryMs,
    int? MaxDeliveryMs,
    int? AvgReactionMs,
    int? MinReactionMs,
    int? MaxReactionMs);
