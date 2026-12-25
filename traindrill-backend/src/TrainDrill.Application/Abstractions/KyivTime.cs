namespace TrainDrill.Application.Abstractions;

public static class KyivTime
{
    // Windows doesn't know the newer id "Europe/Kyiv".
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Kiev");

    public static DateTimeOffset FromUtc(DateTimeOffset time)
    {
        return TimeZoneInfo.ConvertTime(time, Zone);
    }

    public static DateTimeOffset StartOfDayUtc(DateOnly date)
    {
        var local = date.ToDateTime(TimeOnly.MinValue);
        return new DateTimeOffset(local, Zone.GetUtcOffset(local)).ToUniversalTime();
    }
}
