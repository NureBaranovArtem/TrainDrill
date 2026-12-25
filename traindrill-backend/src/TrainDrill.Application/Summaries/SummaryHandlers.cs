using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Application.Summaries;

public sealed class WriteSummaryHandler(IDrillRepository drills, SummaryGenerator generator, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid drillId, CancellationToken ct)
    {
        var drill = await drills.GetAsync(drillId, ct) ?? throw new NotFoundException(nameof(Drill), drillId);
        drill.EnsureCompleted();
        var summary = await generator.GenerateAsync(drillId, ct);
        drill.SetSummary(summary.Text, summary.IsFromLlm);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

public sealed class RegenerateSummaryHandler(
    IDrillRepository drills,
    SummaryGenerator generator,
    IAuditLog audit,
    IUnitOfWork unitOfWork)
{
    public async Task<SummaryResponse> HandleAsync(Guid drillId, CancellationToken ct)
    {
        var drill = await drills.GetAsync(drillId, ct) ?? throw new NotFoundException(nameof(Drill), drillId);
        drill.EnsureCompleted();
        var summary = await generator.GenerateAsync(drillId, ct);
        drill.SetSummary(summary.Text, summary.IsFromLlm);
        audit.Record("Drill.RegenerateSummary", nameof(Drill), drillId);
        await unitOfWork.SaveChangesAsync(ct);
        return summary;
    }
}
