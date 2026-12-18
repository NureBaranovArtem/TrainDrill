using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Abstractions;

namespace TrainDrill.Infrastructure.Persistence;

internal sealed class SystemSettingsStore(TrainDrillDbContext db) : ISystemSettings
{
    public async Task<SystemSettings> GetAsync(CancellationToken ct)
    {
        var values = await db.Settings.AsNoTracking().ToDictionaryAsync(s => s.Key, s => s.Value, ct);
        return new SystemSettings(
            int.Parse(values[nameof(SystemSettings.DefaultDeadlineSeconds)], CultureInfo.InvariantCulture),
            int.Parse(values[nameof(SystemSettings.DefaultThresholdPercent)], CultureInfo.InvariantCulture),
            double.Parse(values[nameof(SystemSettings.TemperatureWarningCelsius)], CultureInfo.InvariantCulture),
            int.Parse(values[nameof(SystemSettings.OnlineTimeoutSeconds)], CultureInfo.InvariantCulture));
    }
}
