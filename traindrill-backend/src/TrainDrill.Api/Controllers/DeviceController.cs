using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Api.Auth;
using TrainDrill.Application.Devices;

namespace TrainDrill.Api.Controllers;

[ApiController, Route("api/device"), Authorize(AuthenticationSchemes = DeviceKeyAuthenticationHandler.SchemeName)]
public sealed class DeviceController : ControllerBase
{
    [HttpPost("heartbeat"), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Heartbeat(
        HeartbeatRequest request, [FromServices] HeartbeatHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(User.GetId(), request, ct);
        return NoContent();
    }
}
