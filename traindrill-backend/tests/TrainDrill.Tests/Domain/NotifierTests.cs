namespace TrainDrill.Tests.Domain;

public sealed class NotifierTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(90);

    [Fact]
    public void NeverSeen_IsNeitherOnlineNorOverheating()
    {
        var notifier = TestData.Notifier(Guid.NewGuid());

        Assert.False(notifier.IsOnline(TestData.Now, Timeout));
        Assert.False(notifier.IsOverheating(45));
    }

    [Theory]
    [InlineData(90, true)]
    [InlineData(91, false)]
    public void IsOnline_DependsOnLastHeartbeat(int secondsLater, bool expected)
    {
        var notifier = TestData.Notifier(Guid.NewGuid());
        notifier.RecordHeartbeat(20, TestData.Now);

        Assert.Equal(expected, notifier.IsOnline(TestData.Now.AddSeconds(secondsLater), Timeout));
    }

    [Theory]
    [InlineData(44.9, false)]
    [InlineData(45, true)]
    public void IsOverheating_ThresholdIsIncluded(double temperature, bool expected)
    {
        var notifier = TestData.Notifier(Guid.NewGuid());
        notifier.RecordHeartbeat(temperature, TestData.Now);

        Assert.Equal(expected, notifier.IsOverheating(45));
    }

    [Fact]
    public void TakeRebootRequest_ReturnsTrueOnce()
    {
        var notifier = TestData.Notifier(Guid.NewGuid());
        notifier.RequestReboot();

        Assert.True(notifier.TakeRebootRequest());
        Assert.False(notifier.TakeRebootRequest());
    }
}
