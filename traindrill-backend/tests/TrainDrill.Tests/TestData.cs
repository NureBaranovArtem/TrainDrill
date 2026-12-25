using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Tests;

internal static class TestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 18, 12, 0, 0, TimeSpan.Zero);

    public static Drill Draft(int threshold, params Guid[] groupIds)
    {
        return Drill.Create(DrillType.Evacuation, groupIds, 60, threshold, null, Guid.NewGuid(), Now);
    }

    public static Notifier Notifier(Guid groupId)
    {
        return TrainDrill.Domain.Notifiers.Notifier.Register(
            "N",
            "Room",
            groupId,
            "Person",
            "+380000000000",
            Guid.NewGuid().ToString());
    }

    public static List<Notifier> Notifiers(Guid groupId, int count)
    {
        return Enumerable.Range(0, count).Select(_ => Notifier(groupId)).ToList();
    }
}
