using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Drills;
using TrainDrill.Application.Summaries;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

/// <summary>Drills. Organisers only.</summary>
[ApiController]
[Route("api/drills")]
[Authorize(Roles = nameof(UserRole.Organizer))]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public sealed class DrillsController(IDrillQueries queries) : ControllerBase
{
    /// <summary>Lists drills, newest first.</summary>
    /// <param name="status">Leave out to list drills in every status. Completed is the archive.</param>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DrillDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IReadOnlyList<DrillDto>> List(DrillStatus? status, CancellationToken ct)
    {
        return await queries.ListAsync(status, ct);
    }

    /// <summary>Returns one drill.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<DrillDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<DrillDto> Get(Guid id, CancellationToken ct)
    {
        var drill = await queries.GetAsync(id, ct);
        if (drill is null)
        {
            throw new NotFoundException(nameof(Drill), id);
        }

        return drill;
    }

    /// <summary>Creates a drill as a draft.</summary>
    [HttpPost]
    [ProducesResponseType<DrillDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        SaveDrillRequest request,
        [FromServices] CreateDrillHandler handler,
        CancellationToken ct)
    {
        var id = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id }, await Get(id, ct));
    }

    /// <summary>Changes a draft. Any other status gives 409.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        SaveDrillRequest request,
        [FromServices] UpdateDrillHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>Deletes a draft. Any other status gives 409.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, [FromServices] DeleteDrillHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    /// <summary>Starts a draft: every enabled notifier in its groups gets an alert command.</summary>
    /// <remarks>
    /// Gives 409 if a group is already in a running drill or has no enabled notifier.
    /// The drill completes by itself when everyone has confirmed or the deadline passes.
    /// </remarks>
    [HttpPost("{id:guid}/start")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Start(Guid id, [FromServices] StartDrillHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    /// <summary>Cancels a running drill. It gets no result.</summary>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id, [FromServices] CancelDrillHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    /// <summary>Returns the drill's state by group and notifier, during the drill and after it.</summary>
    [HttpGet("{id:guid}/status")]
    [ProducesResponseType<DrillStatusDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<DrillStatusDto> GetStatus(Guid id, CancellationToken ct)
    {
        return await queries.GetStatusAsync(id, ct) ?? throw new NotFoundException(nameof(Drill), id);
    }

    /// <summary>
    /// Lists the drill's device events, oldest first: deliveries, confirmations and heartbeats sent during it.
    /// </summary>
    [HttpGet("{id:guid}/events")]
    [ProducesResponseType<IReadOnlyList<DeviceEventDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IReadOnlyList<DeviceEventDto>> GetEvents(Guid id, CancellationToken ct)
    {
        return await queries.GetEventsAsync(id, ct) ?? throw new NotFoundException(nameof(Drill), id);
    }

    /// <summary>Writes the summary of a completed drill again and returns it.</summary>
    [HttpPost("{id:guid}/summary")]
    [ProducesResponseType<SummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<SummaryResponse> RegenerateSummary(
        Guid id,
        [FromServices] RegenerateSummaryHandler handler,
        CancellationToken ct)
    {
        return await handler.HandleAsync(id, ct);
    }
}
