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

    public async Task UpdateAsync(SystemSettings settings, CancellationToken ct)
    {
        var rows = await db.Settings.ToDictionaryAsync(s => s.Key, ct);
        Set(nameof(SystemSettings.DefaultDeadlineSeconds), settings.DefaultDeadlineSeconds);
        Set(nameof(SystemSettings.DefaultThresholdPercent), settings.DefaultThresholdPercent);
        Set(nameof(SystemSettings.TemperatureWarningCelsius), settings.TemperatureWarningCelsius);
        Set(nameof(SystemSettings.OnlineTimeoutSeconds), settings.OnlineTimeoutSeconds);

        void Set(string key, IFormattable value)
        {
            rows[key].Value = value.ToString(null, CultureInfo.InvariantCulture);
        }
    }
}
