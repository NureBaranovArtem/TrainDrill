using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Drills;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

[ApiController, Route("api/drills"), Authorize(Roles = nameof(UserRole.Organizer))]
public sealed class DrillsController(IDrillQueries queries) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<DrillDto>> List(DrillStatus? status, CancellationToken ct) => queries.ListAsync(status, ct);

    [HttpGet("{id:guid}")]
    public async Task<DrillDto> Get(Guid id, CancellationToken ct) =>
        await queries.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Drill), id);

    [HttpPost, ProducesResponseType<DrillDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        SaveDrillRequest request, [FromServices] CreateDrillHandler handler, CancellationToken ct)
    {
        var id = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id }, await Get(id, ct));
    }

    [HttpPut("{id:guid}"), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        Guid id, SaveDrillRequest request, [FromServices] UpdateDrillHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}"), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, [FromServices] DeleteDrillHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
