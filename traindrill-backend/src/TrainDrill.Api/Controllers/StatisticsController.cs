using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Statistics;
using TrainDrill.Domain.Common;
using TrainDrill.Domain.Groups;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

/// <summary>Drill statistics. Organisers only.</summary>
[ApiController]
[Route("api/stats")]
[Authorize(Roles = nameof(UserRole.Organizer))]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public sealed class StatisticsController(IStatisticsQueries queries) : ControllerBase
{
    private const string MinDate = "2000-01-01";
    private const string MaxDate = "2100-01-01";

    /// <summary>Returns a group's results over the completed drills that started in the period.</summary>
    /// <param name="from">First day in Kyiv time, such as 2026-12-01. Leave out for no lower limit.</param>
    /// <param name="to">Last day in Kyiv time, included. Leave out for no upper limit.</param>
    [HttpGet("groups/{id:guid}")]
    [ProducesResponseType<GroupStatisticsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<GroupStatisticsDto> GetGroup(
        Guid id,
        [Range(typeof(DateOnly), MinDate, MaxDate)] DateOnly? from,
        [Range(typeof(DateOnly), MinDate, MaxDate)] DateOnly? to,
        CancellationToken ct)
    {
        if (from > to)
        {
            throw new InvalidValueException("The period must not end before it starts.");
        }

        return await queries.GetGroupAsync(id, from, to, ct) ?? throw new NotFoundException(nameof(Group), id);
    }
}
