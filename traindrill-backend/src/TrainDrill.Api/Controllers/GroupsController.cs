using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Groups;
using TrainDrill.Domain.Groups;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

/// <summary>
/// Alert groups. Admins can read them, because they assign notifiers to them. Only organisers change them.
/// </summary>
[ApiController]
[Route("api/groups")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class GroupsController(IGroupQueries queries) : ControllerBase
{
    /// <summary>Lists all groups with their notifier counts.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<GroupDto>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<GroupDto>> List(CancellationToken ct)
    {
        return await queries.ListAsync(ct);
    }

    /// <summary>Returns one group.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<GroupDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<GroupDto> Get(Guid id, CancellationToken ct)
    {
        var group = await queries.GetAsync(id, ct);
        if (group is null)
        {
            throw new NotFoundException(nameof(Group), id);
        }

        return group;
    }

    /// <summary>Creates a group. The name must be unique.</summary>
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Organizer))]
    [ProducesResponseType<GroupDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        SaveGroupRequest request,
        [FromServices] CreateGroupHandler handler,
        CancellationToken ct)
    {
        var id = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id }, await Get(id, ct));
    }

    /// <summary>Changes a group.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Organizer))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        SaveGroupRequest request,
        [FromServices] UpdateGroupHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>Deletes a group. Fails with 409 if a notifier or drill refers to it.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Organizer))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, [FromServices] DeleteGroupHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
