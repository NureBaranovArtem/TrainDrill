using System.ComponentModel.DataAnnotations;
using TrainDrill.Domain.Drills;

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
    DateTimeOffset? EndedAt);

public interface IDrillQueries
{
    Task<IReadOnlyList<DrillDto>> ListAsync(DrillStatus? status, CancellationToken ct);
    Task<DrillDto?> GetAsync(Guid id, CancellationToken ct);
}
