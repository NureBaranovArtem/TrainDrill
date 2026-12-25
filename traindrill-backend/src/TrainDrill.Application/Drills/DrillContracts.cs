using System.ComponentModel.DataAnnotations;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Application.Drills;

/// <param name="DeadlineSeconds">60–900. Leave out to use the default from settings.</param>
/// <param name="ThresholdPercent">1–100. Leave out to use the default from settings.</param>
public sealed record SaveDrillRequest(
    [Required] DrillType? Type,
    [Required, MinLength(1)] Guid[] GroupIds,
    int? DeadlineSeconds,
    int? ThresholdPercent,
    [MaxLength(1000)] string? Comment);

public sealed record DrillDto(
    Guid Id,
    DrillType Type,
    DrillStatus Status,
    string? Comment,
    int DeadlineSeconds,
    int ThresholdPercent,
    IReadOnlyList<Guid> GroupIds,
    Guid CreatedById,
    DateTimeOffset CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? EndedAt,
    DrillResult? Result,
    string? SummaryText,
    bool? SummaryIsFromLlm);

/// <param name="DeadlineAt">When the drill ends if not everyone confirms earlier.</param>
/// <param name="Groups">Empty for a draft.</param>
public sealed record DrillStatusDto(
    Guid Id,
    DrillStatus Status,
    DateTimeOffset? StartedAt,
    DateTimeOffset? DeadlineAt,
    DateTimeOffset? EndedAt,
    int ThresholdPercent,
    int Total,
    int Delivered,
    int Confirmed,
    IReadOnlyList<GroupStatusDto> Groups);

/// <param name="Result">Result so far; final once the drill has ended.</param>
public sealed record GroupStatusDto(
    Guid GroupId,
    string Name,
    DrillResult Result,
    IReadOnlyList<NotifierStatusDto> Notifiers);

public sealed record NotifierStatusDto(
    Guid NotifierId,
    string Name,
    string Location,
    AlertCommandStatus Status,
    DateTimeOffset? DeliveredAt,
    DateTimeOffset? ConfirmedAt,
    double? TemperatureAtConfirm);

public sealed record DeviceEventDto(
    long Id,
    Guid NotifierId,
    Guid? DrillId,
    DeviceEventType Type,
    double? Temperature,
    DateTimeOffset? DeviceTime,
    DateTimeOffset ServerTime);

public interface IDrillQueries
{
    Task<IReadOnlyList<DrillDto>> ListAsync(DrillStatus? status, CancellationToken ct);
    Task<DrillDto?> GetAsync(Guid id, CancellationToken ct);
    Task<DrillStatusDto?> GetStatusAsync(Guid id, CancellationToken ct);

    /// <summary>Includes the heartbeats that the drill's notifiers sent while it was running.</summary>
    Task<IReadOnlyList<DeviceEventDto>?> GetEventsAsync(Guid id, CancellationToken ct);
}
