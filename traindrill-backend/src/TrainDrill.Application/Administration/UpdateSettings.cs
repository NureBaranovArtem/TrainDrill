using TrainDrill.Application.Abstractions;

namespace TrainDrill.Application.Administration;

public sealed class UpdateSettingsHandler(ISystemSettings settings, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(UpdateSettingsRequest request, CancellationToken ct)
    {
        var values = new SystemSettings(
            request.DefaultDeadlineSeconds!.Value,
            request.DefaultThresholdPercent!.Value,
            request.TemperatureWarningCelsius!.Value,
            request.OnlineTimeoutSeconds!.Value);
        await settings.UpdateAsync(values, ct);
        audit.Record("Settings.Update", "Settings", null);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
