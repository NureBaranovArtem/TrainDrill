using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Users;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

/// <summary>User accounts. Admins only.</summary>
[ApiController]
[Route("api/users")]
[Authorize(Roles = nameof(UserRole.Admin))]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public sealed class UsersController(IUserQueries queries) : ControllerBase
{
    /// <summary>Lists all user accounts.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UserDto>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<UserDto>> List(CancellationToken ct)
    {
        return await queries.ListAsync(ct);
    }

    /// <summary>Returns one user account.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<UserDto> Get(Guid id, CancellationToken ct)
    {
        var user = await queries.GetAsync(id, ct);
        if (user is null)
        {
            throw new NotFoundException(nameof(Domain.Users.User), id);
        }

        return user;
    }

    /// <summary>Creates a user account.</summary>
    [HttpPost]
    [ProducesResponseType<UserDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        CreateUserRequest request,
        [FromServices] CreateUserHandler handler,
        CancellationToken ct)
    {
        var id = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id }, await Get(id, ct));
    }

    /// <summary>Changes a user account. Admins can't disable themselves or change their own role.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateUserRequest request,
        [FromServices] UpdateUserHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>
    /// Deletes a user account. Fails with 409 if other records refer to it; disable the account instead.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, [FromServices] DeleteUserHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
