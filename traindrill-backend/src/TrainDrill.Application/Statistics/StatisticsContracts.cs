using TrainDrill.Domain.Drills;

namespace TrainDrill.Application.Statistics;

/// <summary>Results of one group over its completed drills in the period.</summary>
/// <param name="From">First day, Kyiv time.</param>
/// <param name="To">Last day, Kyiv time.</param>
/// <param name="Drills">The group's result in each drill, oldest first.</param>
public sealed record GroupStatisticsDto(
    Guid GroupId,
    string Name,
    DateOnly? From,
    DateOnly? To,
    int DrillCount,
    int PassedCount,
    double PassedPercent,
    int TotalAlerts,
    int ConfirmedAlerts,
    double ConfirmedPercent,
    TimingMetrics Delivery,
    TimingMetrics Reaction,
    IReadOnlyList<GroupDrillDto> Drills);

public sealed record GroupDrillDto(Guid DrillId, DrillType Type, DateTimeOffset StartedAt, DrillResult Result);

public interface IStatisticsQueries
{
    Task<GroupStatisticsDto?> GetGroupAsync(Guid groupId, DateOnly? from, DateOnly? to, CancellationToken ct);
}
