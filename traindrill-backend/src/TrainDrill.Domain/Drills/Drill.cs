using TrainDrill.Domain.Common;
using TrainDrill.Domain.Notifiers;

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
    public const int MinDeadlineSeconds = 60;
    public const int MaxDeadlineSeconds = 900;
    public const int MinThresholdPercent = 1;
    public const int MaxThresholdPercent = 100;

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
    public DateTimeOffset? DeadlineAt => StartedAt?.AddSeconds(DeadlineSeconds);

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

        DeadlineSeconds = Guard.InRange(deadlineSeconds, MinDeadlineSeconds, MaxDeadlineSeconds, "Deadline");
        ThresholdPercent = Guard.InRange(thresholdPercent, MinThresholdPercent, MaxThresholdPercent, "Threshold");
        Type = type;
        Comment = comment;

        _groups.RemoveAll(g => !groupIds.Contains(g.GroupId));
        var newGroupIds = groupIds.Distinct().Except(_groups.Select(g => g.GroupId)).ToList();
        _groups.AddRange(newGroupIds.Select(id => new DrillGroup(id)));
    }

    public IReadOnlyList<AlertCommand> Start(IReadOnlyCollection<Notifier> enabledNotifiers, DateTimeOffset now)
    {
        if (Status != DrillStatus.Draft)
        {
            throw new ConflictException("Only a draft drill can be started.");
        }

        if (_groups.Any(g => enabledNotifiers.All(n => n.GroupId != g.GroupId)))
        {
            throw new ConflictException("Every selected group needs at least one enabled notifier.");
        }

        Status = DrillStatus.Running;
        StartedAt = now;
        return enabledNotifiers.Select(n => AlertCommand.Create(Id, n.Id, n.GroupId, now)).ToList();
    }

    public bool IsPastDeadline(DateTimeOffset now)
    {
        return now > DeadlineAt;
    }

    public bool CanComplete(IReadOnlyCollection<AlertCommand> commands, DateTimeOffset now)
    {
        return Status == DrillStatus.Running
            && (IsPastDeadline(now) || commands.All(c => c.Status == AlertCommandStatus.Confirmed));
    }

    public void Complete(IReadOnlyCollection<AlertCommand> commands, DateTimeOffset now)
    {
        if (!CanComplete(commands, now))
        {
            throw new ConflictException("The drill can't be completed yet.");
        }

        foreach (var command in commands)
        {
            command.TimeOut();
        }

        Status = DrillStatus.Completed;
        EndedAt = now;
        Result = DrillEvaluator.Evaluate(commands, ThresholdPercent);
    }

    public void Cancel(IReadOnlyCollection<AlertCommand> commands, DateTimeOffset now)
    {
        if (Status != DrillStatus.Running)
        {
            throw new ConflictException("Only a running drill can be cancelled.");
        }

        foreach (var command in commands)
        {
            command.Cancel();
        }

        Status = DrillStatus.Cancelled;
        EndedAt = now;
    }

    public void SetSummary(string text, bool isFromLlm)
    {
        EnsureCompleted();
        SummaryText = text;
        SummaryIsFromLlm = isFromLlm;
    }

    public void EnsureCompleted()
    {
        if (Status != DrillStatus.Completed)
        {
            throw new ConflictException("Only a completed drill has a summary.");
        }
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
