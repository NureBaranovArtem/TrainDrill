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
}
