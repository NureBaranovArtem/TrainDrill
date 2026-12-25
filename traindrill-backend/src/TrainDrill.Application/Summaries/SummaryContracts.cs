using TrainDrill.Domain.Drills;

namespace TrainDrill.Application.Summaries;

/// <summary>Everything a summary is written from. It goes to the LLM, so it must hold no personal data.</summary>
/// <param name="Undelivered">Notifiers that never reported the alert.</param>
/// <param name="Previous">The latest earlier completed drill with the same groups.</param>
public sealed record SummaryFacts(
    DrillType Type,
    DateTimeOffset StartedAt,
    int DeadlineSeconds,
    int ThresholdPercent,
    DrillResult Result,
    int Undelivered,
    IReadOnlyList<GroupFacts> Groups,
    PreviousDrillFacts? Previous);

public sealed record GroupFacts(string Name, DrillResult Result);

public sealed record PreviousDrillFacts(DrillType Type, DateTimeOffset StartedAt, DrillResult Result);

public sealed record SummaryResponse(string Text, bool IsFromLlm);

public interface ISummaryQueries
{
    /// <summary>The drill must be completed.</summary>
    Task<SummaryFacts> GetFactsAsync(Guid drillId, CancellationToken ct);
}
