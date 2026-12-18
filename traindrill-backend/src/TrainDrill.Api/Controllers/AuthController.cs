using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Auth;

namespace TrainDrill.Api.Controllers;

[ApiController, Route("api/auth"), AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    [HttpPost("login")]
    public Task<LoginResponse> Login(LoginRequest request, [FromServices] LoginHandler handler, CancellationToken ct) =>
        handler.HandleAsync(request, ct);
}
