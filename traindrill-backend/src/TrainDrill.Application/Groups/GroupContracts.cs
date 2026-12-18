using System.ComponentModel.DataAnnotations;

namespace TrainDrill.Application.Groups;

public sealed record SaveGroupRequest([Required, MaxLength(100)] string Name, [MaxLength(500)] string? Description);

public sealed record GroupDto(Guid Id, string Name, string? Description, int NotifierCount);

public interface IGroupQueries
{
    Task<IReadOnlyList<GroupDto>> ListAsync(CancellationToken ct);
    Task<GroupDto?> GetAsync(Guid id, CancellationToken ct);
}
