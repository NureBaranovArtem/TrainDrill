using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Auth;

namespace TrainDrill.Api.Controllers;

/// <summary>Sign-in for admins and organisers.</summary>
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    /// <summary>Signs a user in and returns a JWT that is valid for 2 hours.</summary>
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<LoginResponse> Login(
        LoginRequest request,
        [FromServices] LoginHandler handler,
        CancellationToken ct)
    {
        return await handler.HandleAsync(request, ct);
    }
}
