using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Administration;

namespace TrainDrill.Infrastructure.Persistence.Configurations;

internal sealed class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    public void Configure(EntityTypeBuilder<Setting> builder)
    {
        builder.HasKey(s => s.Key);
        builder.Property(s => s.Key).HasMaxLength(50);
        builder.Property(s => s.Value).HasMaxLength(200);
        builder.HasData(
            new Setting { Key = nameof(SystemSettings.DefaultDeadlineSeconds), Value = "180" },
            new Setting { Key = nameof(SystemSettings.DefaultThresholdPercent), Value = "80" },
            new Setting { Key = nameof(SystemSettings.TemperatureWarningCelsius), Value = "45" },
            new Setting { Key = nameof(SystemSettings.OnlineTimeoutSeconds), Value = "90" });
    }
}
