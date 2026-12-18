using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Users;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

[ApiController, Route("api/users"), Authorize(Roles = nameof(UserRole.Admin))]
public sealed class UsersController(IUserQueries queries) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<UserDto>> List(CancellationToken ct) => queries.ListAsync(ct);

    [HttpGet("{id:guid}")]
    public async Task<UserDto> Get(Guid id, CancellationToken ct) =>
        await queries.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Domain.Users.User), id);

    [HttpPost, ProducesResponseType<UserDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        CreateUserRequest request, [FromServices] CreateUserHandler handler, CancellationToken ct)
    {
        var id = await handler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id }, await Get(id, ct));
    }

    [HttpPut("{id:guid}"), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        Guid id, UpdateUserRequest request, [FromServices] UpdateUserHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}"), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, [FromServices] DeleteUserHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(id, ct);
        return NoContent();
    }
}
