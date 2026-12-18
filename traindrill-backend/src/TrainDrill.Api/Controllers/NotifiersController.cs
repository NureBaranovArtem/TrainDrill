using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Notifiers;
using TrainDrill.Domain.Notifiers;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

[ApiController, Route("api/notifiers"), Authorize(Roles = nameof(UserRole.Admin))]
public sealed class NotifiersController(INotifierQueries queries) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<NotifierDto>> List(CancellationToken ct) => queries.ListAsync(ct);

    [HttpGet("{id:guid}")]
    public async Task<NotifierDto> Get(Guid id, CancellationToken ct) =>
        await queries.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Notifier), id);

    /// <summary>Registers a notifier. The device key is shown only in this response.</summary>
    [HttpPost, ProducesResponseType<DeviceKeyResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Register(
        RegisterNotifierRequest request, [FromServices] RegisterNotifierHandler handler, CancellationToken ct)
    {
        var response = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}"), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        Guid id, UpdateNotifierRequest request, [FromServices] UpdateNotifierHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}"), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, [FromServices] DeleteNotifierHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }

    /// <summary>Issues a new device key. The old key stops working at once.</summary>
    [HttpPost("{id:guid}/device-key")]
    public Task<DeviceKeyResponse> ReplaceDeviceKey(
        Guid id, [FromServices] ReplaceDeviceKeyHandler handler, CancellationToken ct) => handler.HandleAsync(id, ct);
}
