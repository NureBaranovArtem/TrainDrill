using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Groups;
using TrainDrill.Domain.Groups;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

/// <summary>Admins can read groups, because they assign notifiers to them. Only organisers change them.</summary>
[ApiController, Route("api/groups"), Authorize]
public sealed class GroupsController(IGroupQueries queries) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<GroupDto>> List(CancellationToken ct) => queries.ListAsync(ct);

    [HttpGet("{id:guid}")]
    public async Task<GroupDto> Get(Guid id, CancellationToken ct) =>
        await queries.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Group), id);

    [HttpPost, Authorize(Roles = nameof(UserRole.Organizer)), ProducesResponseType<GroupDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        SaveGroupRequest request, [FromServices] CreateGroupHandler handler, CancellationToken ct)
    {
        var id = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id }, await Get(id, ct));
    }

    [HttpPut("{id:guid}"), Authorize(Roles = nameof(UserRole.Organizer)), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        Guid id, SaveGroupRequest request, [FromServices] UpdateGroupHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}"), Authorize(Roles = nameof(UserRole.Organizer)), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, [FromServices] DeleteGroupHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
