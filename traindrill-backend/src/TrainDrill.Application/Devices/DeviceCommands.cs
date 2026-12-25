using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Application.Devices;

public enum DeviceCommandKind
{
    Idle,
    Alert,
    Reboot
}

/// <param name="Kind">Idle means no active alert: switch the LED off.</param>
/// <param name="Id">Alert command id. Only for Alert.</param>
/// <param name="DrillType">Selects the LED pattern. Only for Alert.</param>
public sealed record DeviceCommandResponse(
    DeviceCommandKind Kind,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Guid? Id = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] DrillType? DrillType = null);

/// <param name="DeviceTime">Leave out if the device's clock isn't synchronised; the server's time is used.</param>
public sealed record DeliveredRequest(DateTimeOffset? DeviceTime);

/// <param name="DeviceTime">Leave out if the device's clock isn't synchronised; the server's time is used.</param>
/// <param name="Temperature">Leave out if the sensor can't be read.</param>
public sealed record ConfirmRequest(DateTimeOffset? DeviceTime, [Range(-40.0, 125.0)] double? Temperature);

public sealed class GetDeviceCommandHandler(
    INotifierRepository notifiers,
    IDrillRepository drills,
    IAlertCommandRepository commands,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<DeviceCommandResponse> HandleAsync(Guid notifierId, CancellationToken ct)
    {
        var command = await commands.GetActiveForNotifierAsync(notifierId, ct);
        if (command is not null)
        {
            var drill = await drills.GetAsync(command.DrillId, ct)
                ?? throw new NotFoundException(nameof(Drill), command.DrillId);
            if (!drill.IsPastDeadline(clock.GetUtcNow()))
            {
                return new DeviceCommandResponse(DeviceCommandKind.Alert, command.Id, drill.Type);
            }
        }

        var notifier = await notifiers.GetAsync(notifierId, ct)
            ?? throw new NotFoundException(nameof(Notifier), notifierId);
        if (!notifier.TakeRebootRequest())
        {
            return new DeviceCommandResponse(DeviceCommandKind.Idle);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return new DeviceCommandResponse(DeviceCommandKind.Reboot);
    }
}

public sealed class ReportDeliveredHandler(
    INotifierRepository notifiers,
    IDrillRepository drills,
    IAlertCommandRepository commands,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task HandleAsync(Guid notifierId, Guid commandId, DeliveredRequest request, CancellationToken ct)
    {
        var command = await commands.GetAsync(commandId, ct);
        if (command is null || command.NotifierId != notifierId)
        {
            throw new NotFoundException(nameof(AlertCommand), commandId);
        }

        var drill = await drills.GetAsync(command.DrillId, ct)
            ?? throw new NotFoundException(nameof(Drill), command.DrillId);
        var now = clock.GetUtcNow();
        if (!command.MarkDelivered(drill, request.DeviceTime, now))
        {
            return;
        }

        notifiers.AddEvent(DeviceEvent.Delivered(notifierId, drill.Id, request.DeviceTime, now));
        await unitOfWork.SaveChangesAsync(ct);
    }
}

public sealed class ConfirmAlertHandler(
    INotifierRepository notifiers,
    IDrillRepository drills,
    IAlertCommandRepository commands,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task HandleAsync(Guid notifierId, Guid commandId, ConfirmRequest request, CancellationToken ct)
    {
        var command = await commands.GetAsync(commandId, ct);
        if (command is null || command.NotifierId != notifierId)
        {
            throw new NotFoundException(nameof(AlertCommand), commandId);
        }

        var drill = await drills.GetAsync(command.DrillId, ct)
            ?? throw new NotFoundException(nameof(Drill), command.DrillId);
        var now = clock.GetUtcNow();
        if (!command.Confirm(drill, request.DeviceTime, request.Temperature, now))
        {
            return;
        }

        var notifier = await notifiers.GetAsync(notifierId, ct)
            ?? throw new NotFoundException(nameof(Notifier), notifierId);
        notifiers.AddEvent(notifier.RecordConfirmation(drill.Id, request.Temperature, request.DeviceTime, now));
        await unitOfWork.SaveChangesAsync(ct);
    }
}
