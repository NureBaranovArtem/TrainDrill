using TrainDrill.Domain.Drills;

namespace TrainDrill.Tests.Domain;

public sealed class DrillEvaluatorTests
{
    private static readonly Guid GroupA = Guid.NewGuid();
    private static readonly Guid GroupB = Guid.NewGuid();
    private static readonly DateTimeOffset Now = TestData.Now;

    private static IReadOnlyList<AlertCommand> Run(Guid groupId, int total, int confirmed)
    {
        var drill = TestData.Draft(80, groupId);
        var commands = drill.Start(TestData.Notifiers(groupId, total), Now);
        for (var i = 0; i < confirmed; i++)
        {
            commands[i].MarkDelivered(drill, null, Now.AddSeconds(i + 1));
            commands[i].Confirm(drill, null, 20, Now.AddSeconds(3 * (i + 1)));
        }

        return commands;
    }

    [Theory]
    [InlineData(5, 4, 80, true)]
    [InlineData(5, 3, 80, false)]
    [InlineData(3, 2, 66, true)]
    [InlineData(3, 2, 67, false)] // 66.7 % must not round up
    [InlineData(1, 0, 1, false)]
    [InlineData(2, 2, 100, true)]
    public void Evaluate_ThresholdBoundary_IsExact(int total, int confirmed, int threshold, bool passed)
    {
        Assert.Equal(passed, DrillEvaluator.Evaluate(Run(GroupA, total, confirmed), threshold).Passed);
    }

    [Fact]
    public void Evaluate_OneGroupFails_DrillFails()
    {
        var commands = Run(GroupA, 9, 9).Concat(Run(GroupB, 1, 0)).ToList();

        var result = DrillEvaluator.Evaluate(commands, 80);
        var groups = DrillEvaluator.EvaluateGroups(commands, 80);

        Assert.Equal(90, result.ConfirmedPercent);
        Assert.False(result.Passed);
        Assert.True(groups.Single(g => g.GroupId == GroupA).Result.Passed);
        Assert.False(groups.Single(g => g.GroupId == GroupB).Result.Passed);
    }

    [Fact]
    public void Evaluate_Times_AreMeasuredOverAvailableData()
    {
        // Delivered after 1 and 2 s, confirmed 2 and 4 s later.
        var result = DrillEvaluator.Evaluate(Run(GroupA, 3, 2), 80);

        Assert.Equal((1500, 1000, 2000), (result.AvgDeliveryMs, result.MinDeliveryMs, result.MaxDeliveryMs));
        Assert.Equal((3000, 2000, 4000), (result.AvgReactionMs, result.MinReactionMs, result.MaxReactionMs));
    }

    [Fact]
    public void Evaluate_NothingDelivered_TimesAreNull()
    {
        var result = DrillEvaluator.Evaluate(Run(GroupA, 2, 0), 80);

        Assert.Null(result.AvgDeliveryMs);
        Assert.Null(result.MaxReactionMs);
    }
}
