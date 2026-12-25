using TrainDrill.Application.Abstractions;

namespace TrainDrill.Tests.Application;

public sealed class KyivTimeTests
{
    [Theory]
    [InlineData("2026-12-01", "2026-11-30T22:00:00Z")]
    [InlineData("2026-07-01", "2026-06-30T21:00:00Z")]
    public void StartOfDayUtc_FollowsDaylightSaving(string date, string expected)
    {
        Assert.Equal(DateTimeOffset.Parse(expected), KyivTime.StartOfDayUtc(DateOnly.Parse(date)));
    }
}
