using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using TrainDrill.Application.Abstractions;

namespace TrainDrill.Api.Auth;

internal sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid Id => accessor.HttpContext!.User.GetId();
}

internal static class ClaimsPrincipalExtensions
{
    /// <summary>The id of the signed-in user, or of the notifier for device requests.</summary>
    public static Guid GetId(this ClaimsPrincipal principal) =>
        Guid.Parse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
}
