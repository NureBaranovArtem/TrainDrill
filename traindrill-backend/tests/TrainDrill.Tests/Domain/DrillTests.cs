using TrainDrill.Domain.Common;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Tests.Domain;

public sealed class DrillTests
{
    private static readonly Guid GroupA = Guid.NewGuid();
    private static readonly Guid GroupB = Guid.NewGuid();

    private static Drill Create(int deadline = 180, int threshold = 80, params Guid[] groups)
    {
        return Drill.Create(
            DrillType.Evacuation,
            groups,
            deadline,
            threshold,
            null,
            Guid.NewGuid(),
            DateTimeOffset.UnixEpoch);
    }

    [Fact]
    public void Create_ValidValues_IsDraft()
    {
        Assert.Equal(DrillStatus.Draft, Create(groups: GroupA).Status);
    }

    [Theory]
    [InlineData(60, 1)]
    [InlineData(900, 100)]
    public void Create_BoundaryValues_Succeeds(int deadline, int threshold)
    {
        Assert.Equal(deadline, Create(deadline, threshold, GroupA).DeadlineSeconds);
    }

    [Theory]
    [InlineData(59, 80)]
    [InlineData(901, 80)]
    [InlineData(180, 0)]
    [InlineData(180, 101)]
    public void Create_OutOfRange_Throws(int deadline, int threshold)
    {
        Assert.Throws<InvalidValueException>(() => Create(deadline, threshold, GroupA));
    }

    [Fact]
    public void Create_NoGroups_Throws()
    {
        Assert.Throws<InvalidValueException>(() => Create());
    }

    [Fact]
    public void Create_RepeatedGroup_IsStoredOnce()
    {
        Assert.Single(Create(groups: [GroupA, GroupA]).Groups);
    }

    [Fact]
    public void Update_OtherGroups_ReplacesThem()
    {
        var drill = Create(groups: GroupA);

        drill.Update(DrillType.Shelter, [GroupB], 60, 50, "comment");

        Assert.Equal([GroupB], drill.Groups.Select(g => g.GroupId));
    }
}
