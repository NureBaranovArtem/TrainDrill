using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TrainDrill.Application.Drills;
using TrainDrill.Application.Summaries;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Infrastructure;

internal sealed class DrillWorker(
    IServiceScopeFactory scopes,
    TimeProvider clock,
    ILogger<DrillWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(5);

    // Separate loops, so a slow LLM call doesn't delay the completion of other drills.
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.WhenAll(
            RepeatAsync("Completing drills", CompleteDueDrillsAsync, stoppingToken),
            RepeatAsync("Writing a summary", WriteNextSummaryAsync, stoppingToken));
    }

    private async Task RepeatAsync(string step, Func<CancellationToken, Task> action, CancellationToken ct)
    {
        using var timer = new PeriodicTimer(Interval, clock);
        while (await timer.WaitForNextTickAsync(ct))
        {
            await RunSafelyAsync(step, action, ct);
        }
    }

    private async Task CompleteDueDrillsAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var ids = await scope.ServiceProvider.GetRequiredService<IDrillRepository>().GetRunningIdsAsync(ct);
        foreach (var id in ids)
        {
            await RunSafelyAsync($"Completing drill {id}", token => CompleteDrillAsync(id, token), ct);
        }
    }

    // Each drill gets its own scope, so changes that failed to save don't leak into the next one.
    private async Task CompleteDrillAsync(Guid id, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        if (await scope.ServiceProvider.GetRequiredService<CompleteDrillHandler>().HandleAsync(id, ct))
        {
            logger.LogInformation("Drill {DrillId} completed", id);
        }
    }

    private async Task WriteNextSummaryAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var id = await scope.ServiceProvider.GetRequiredService<IDrillRepository>()
            .FindCompletedWithoutSummaryAsync(ct);
        if (id is not null)
        {
            await scope.ServiceProvider.GetRequiredService<WriteSummaryHandler>().HandleAsync(id.Value, ct);
        }
    }

    private async Task RunSafelyAsync(string step, Func<CancellationToken, Task> action, CancellationToken ct)
    {
        try
        {
            await action(ct);
        }
        catch (Exception e) when (!ct.IsCancellationRequested)
        {
            logger.LogError(e, "{Step} failed; the next tick tries again", step);
        }
    }
}
