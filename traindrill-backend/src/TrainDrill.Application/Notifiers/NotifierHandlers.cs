using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Application.Notifiers;

public sealed class RegisterNotifierHandler(
    INotifierRepository notifiers,
    IDeviceKeyService deviceKeys,
    IAuditLog audit,
    IUnitOfWork unitOfWork)
{
    public async Task<DeviceKeyResponse> HandleAsync(RegisterNotifierRequest request, CancellationToken ct)
    {
        var deviceKey = deviceKeys.Generate();
        var notifier = Notifier.Register(
            request.Name,
            request.Location,
            request.GroupId!.Value,
            request.ResponsibleName,
            request.ResponsiblePhone,
            deviceKeys.Hash(deviceKey));
        notifiers.Add(notifier);
        audit.Record("Notifier.Register", nameof(Notifier), notifier.Id);
        await unitOfWork.SaveChangesAsync(ct);
        return new DeviceKeyResponse(notifier.Id, deviceKey);
    }
}

public sealed class UpdateNotifierHandler(INotifierRepository notifiers, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid id, UpdateNotifierRequest request, CancellationToken ct)
    {
        var notifier = await notifiers.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Notifier), id);
        notifier.Update(
            request.Name,
            request.Location,
            request.GroupId!.Value,
            request.ResponsibleName,
            request.ResponsiblePhone,
            request.IsEnabled!.Value);
        audit.Record("Notifier.Update", nameof(Notifier), id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

public sealed class DeleteNotifierHandler(INotifierRepository notifiers, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid id, CancellationToken ct)
    {
        var notifier = await notifiers.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Notifier), id);
        notifiers.Remove(notifier);
        audit.Record("Notifier.Delete", nameof(Notifier), id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

public sealed class ReplaceDeviceKeyHandler(
    INotifierRepository notifiers,
    IDeviceKeyService deviceKeys,
    IAuditLog audit,
    IUnitOfWork unitOfWork)
{
    public async Task<DeviceKeyResponse> HandleAsync(Guid id, CancellationToken ct)
    {
        var notifier = await notifiers.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Notifier), id);
        var deviceKey = deviceKeys.Generate();
        notifier.ReplaceDeviceKey(deviceKeys.Hash(deviceKey));
        audit.Record("Notifier.ReplaceKey", nameof(Notifier), id);
        await unitOfWork.SaveChangesAsync(ct);
        return new DeviceKeyResponse(id, deviceKey);
    }
}

public sealed class RequestRebootHandler(INotifierRepository notifiers, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid id, CancellationToken ct)
    {
        var notifier = await notifiers.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Notifier), id);
        notifier.RequestReboot();
        audit.Record("Notifier.Reboot", nameof(Notifier), id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
