using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Api.Auth;
using TrainDrill.Application.Devices;

namespace TrainDrill.Api.Controllers;

/// <summary>Endpoints for notifiers, which sign in with the X-Device-Key header.</summary>
[ApiController]
[Route("api/device")]
[Authorize(AuthenticationSchemes = DeviceKeyAuthenticationHandler.SchemeName)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class DeviceController : ControllerBase
{
    /// <summary>Records that the notifier is online, with its temperature.</summary>
    [HttpPost("heartbeat")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Heartbeat(
        HeartbeatRequest request,
        [FromServices] HeartbeatHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(User.GetId(), request, ct);
        return NoContent();
    }

    /// <summary>Returns what the notifier should do now: show an alert, stay idle or reboot.</summary>
    [HttpGet("command")]
    [ProducesResponseType<DeviceCommandResponse>(StatusCodes.Status200OK)]
    public async Task<DeviceCommandResponse> GetCommand(
        [FromServices] GetDeviceCommandHandler handler,
        CancellationToken ct)
    {
        return await handler.HandleAsync(User.GetId(), ct);
    }

    /// <summary>Reports that the notifier shows the alert. Repeating it changes nothing.</summary>
    [HttpPost("commands/{id:guid}/delivered")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ReportDelivered(
        Guid id,
        DeliveredRequest request,
        [FromServices] ReportDeliveredHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(User.GetId(), id, request, ct);
        return NoContent();
    }

    /// <summary>
    /// Reports the button press. Gives 409 before delivery, after the deadline or for a closed command.
    /// </summary>
    [HttpPost("commands/{id:guid}/confirm")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Confirm(
        Guid id,
        ConfirmRequest request,
        [FromServices] ConfirmAlertHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(User.GetId(), id, request, ct);
        return NoContent();
    }
}
