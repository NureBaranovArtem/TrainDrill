using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Groups;
using TrainDrill.Domain.Groups;

namespace TrainDrill.Infrastructure.Persistence.Queries;

internal sealed class GroupQueries(TrainDrillDbContext db) : IGroupQueries
{
    public async Task<IReadOnlyList<GroupDto>> ListAsync(CancellationToken ct) =>
        await ToDto(db.Groups.OrderBy(g => g.Name)).ToListAsync(ct);

    public Task<GroupDto?> GetAsync(Guid id, CancellationToken ct) =>
        ToDto(db.Groups.Where(g => g.Id == id)).FirstOrDefaultAsync(ct);

    private IQueryable<GroupDto> ToDto(IQueryable<Group> groups) => groups.AsNoTracking()
        .Select(g => new GroupDto(g.Id, g.Name, g.Description, db.Notifiers.Count(n => n.GroupId == g.Id)));
}
