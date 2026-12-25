namespace TrainDrill.Domain.Drills;

public sealed record GroupResult(Guid GroupId, DrillResult Result);

public sealed record TimingMetrics(int? AverageMs, int? MinMs, int? MaxMs);

public static class DrillEvaluator
{
    /// <summary>The drill passes when every group passes.</summary>
    public static DrillResult Evaluate(IReadOnlyCollection<AlertCommand> commands, int thresholdPercent)
    {
        var passed = commands.Count > 0
            && commands.GroupBy(c => c.GroupId).All(g => GroupPasses(g.ToList(), thresholdPercent));
        return CreateResult(commands, passed);
    }

    public static IReadOnlyList<GroupResult> EvaluateGroups(
        IEnumerable<AlertCommand> commands,
        int thresholdPercent)
    {
        return commands
            .GroupBy(c => c.GroupId)
            .Select(g => new GroupResult(
                g.Key,
                CreateResult(g.ToList(), GroupPasses(g.ToList(), thresholdPercent))))
            .ToList();
    }

    public static TimingMetrics MeasureDelivery(IEnumerable<AlertCommand> commands)
    {
        return Measure(commands.Select(c => c.DeliveryTime));
    }

    public static TimingMetrics MeasureReaction(IEnumerable<AlertCommand> commands)
    {
        return Measure(commands.Select(c => c.ReactionTime));
    }

    public static double Percent(int part, int total)
    {
        return total == 0 ? 0 : Math.Round(100.0 * part / total, 1, MidpointRounding.AwayFromZero);
    }

    private static bool GroupPasses(IReadOnlyCollection<AlertCommand> commands, int thresholdPercent)
    {
        return CountConfirmed(commands) * 100 >= thresholdPercent * commands.Count;
    }

    private static DrillResult CreateResult(IReadOnlyCollection<AlertCommand> commands, bool passed)
    {
        var confirmed = CountConfirmed(commands);
        var delivery = MeasureDelivery(commands);
        var reaction = MeasureReaction(commands);
        return new DrillResult(
            passed,
            commands.Count,
            confirmed,
            Percent(confirmed, commands.Count),
            delivery.AverageMs,
            delivery.MinMs,
            delivery.MaxMs,
            reaction.AverageMs,
            reaction.MinMs,
            reaction.MaxMs);
    }

    private static int CountConfirmed(IEnumerable<AlertCommand> commands)
    {
        return commands.Count(c => c.Status == AlertCommandStatus.Confirmed);
    }

    private static TimingMetrics Measure(IEnumerable<TimeSpan?> times)
    {
        var milliseconds = times.OfType<TimeSpan>().Select(t => t.TotalMilliseconds).ToList();
        if (milliseconds.Count == 0)
        {
            return new TimingMetrics(null, null, null);
        }

        return new TimingMetrics(
            (int)Math.Round(milliseconds.Average()),
            (int)Math.Round(milliseconds.Min()),
            (int)Math.Round(milliseconds.Max()));
    }
}
