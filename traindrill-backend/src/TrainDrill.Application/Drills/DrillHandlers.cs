using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Application.Drills;

public sealed class CreateDrillHandler(
    IDrillRepository drills,
    ISystemSettings settings,
    ICurrentUser currentUser,
    IAuditLog audit,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<Guid> HandleAsync(SaveDrillRequest request, CancellationToken ct)
    {
        var defaults = await settings.GetAsync(ct);
        var drill = Drill.Create(
            request.Type!.Value,
            request.GroupIds,
            request.DeadlineSeconds ?? defaults.DefaultDeadlineSeconds,
            request.ThresholdPercent ?? defaults.DefaultThresholdPercent,
            request.Comment,
            currentUser.Id,
            clock.GetUtcNow());
        drills.Add(drill);
        audit.Record("Drill.Create", nameof(Drill), drill.Id);
        await unitOfWork.SaveChangesAsync(ct);
        return drill.Id;
    }
}

public sealed class UpdateDrillHandler(
    IDrillRepository drills,
    ISystemSettings settings,
    IAuditLog audit,
    IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid id, SaveDrillRequest request, CancellationToken ct)
    {
        var drill = await drills.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Drill), id);
        var defaults = await settings.GetAsync(ct);
        drill.Update(
            request.Type!.Value,
            request.GroupIds,
            request.DeadlineSeconds ?? defaults.DefaultDeadlineSeconds,
            request.ThresholdPercent ?? defaults.DefaultThresholdPercent,
            request.Comment);
        audit.Record("Drill.Update", nameof(Drill), id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

public sealed class DeleteDrillHandler(IDrillRepository drills, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid id, CancellationToken ct)
    {
        var drill = await drills.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Drill), id);
        drill.EnsureDraft();
        drills.Remove(drill);
        audit.Record("Drill.Delete", nameof(Drill), id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
