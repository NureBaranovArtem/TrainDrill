using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Application.Devices;

public sealed record HeartbeatRequest(
    [Required, Range(-40.0, 125.0)] double? Temperature,
    int? Rssi,
    long? UptimeSec,
    [MaxLength(50)] string? Firmware);

public sealed class HeartbeatHandler(
    INotifierRepository notifiers,
    IUnitOfWork unitOfWork,
    TimeProvider clock,
    ILogger<HeartbeatHandler> logger)
{
    public async Task HandleAsync(Guid notifierId, HeartbeatRequest request, CancellationToken ct)
    {
        var notifier = await notifiers.GetAsync(notifierId, ct)
            ?? throw new NotFoundException(nameof(Notifier), notifierId);
        notifiers.AddEvent(notifier.RecordHeartbeat(request.Temperature!.Value, clock.GetUtcNow()));
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Heartbeat from {NotifierId}: rssi {Rssi}, uptime {UptimeSec} s, firmware {Firmware}",
            notifierId,
            request.Rssi,
            request.UptimeSec,
            request.Firmware);
    }
}
