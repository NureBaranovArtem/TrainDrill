using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Notifiers;
using TrainDrill.Domain.Notifiers;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

/// <summary>Notifier registry. Admins only.</summary>
[ApiController]
[Route("api/notifiers")]
[Authorize(Roles = nameof(UserRole.Admin))]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public sealed class NotifiersController(INotifierQueries queries) : ControllerBase
{
    /// <summary>Lists all notifiers with their online and overheating state.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<NotifierDto>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<NotifierDto>> List(CancellationToken ct)
    {
        return await queries.ListAsync(ct);
    }

    /// <summary>Returns one notifier.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<NotifierDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<NotifierDto> Get(Guid id, CancellationToken ct)
    {
        var notifier = await queries.GetAsync(id, ct);
        if (notifier is null)
        {
            throw new NotFoundException(nameof(Notifier), id);
        }

        return notifier;
    }

    /// <summary>Registers a notifier. The device key is shown only in this response.</summary>
    [HttpPost]
    [ProducesResponseType<DeviceKeyResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        RegisterNotifierRequest request,
        [FromServices] RegisterNotifierHandler handler,
        CancellationToken ct)
    {
        var response = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
    }

    /// <summary>Changes a notifier: details, group, responsible person, enabled or disabled.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateNotifierRequest request,
        [FromServices] UpdateNotifierHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>
    /// Deletes a notifier. Fails with 409 if events or drills refer to it; disable the notifier instead.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, [FromServices] DeleteNotifierHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    /// <summary>Issues a new device key. The old key stops working at once.</summary>
    [HttpPost("{id:guid}/device-key")]
    [ProducesResponseType<DeviceKeyResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<DeviceKeyResponse> ReplaceDeviceKey(
        Guid id,
        [FromServices] ReplaceDeviceKeyHandler handler,
        CancellationToken ct)
    {
        return await handler.HandleAsync(id, ct);
    }

    /// <summary>Asks the notifier to restart. It gets the command on its next poll outside a drill.</summary>
    [HttpPost("{id:guid}/reboot")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reboot(
        Guid id,
        [FromServices] RequestRebootHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
