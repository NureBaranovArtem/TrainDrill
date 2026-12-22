using Microsoft.EntityFrameworkCore;
using TrainDrill.Application.Groups;
using TrainDrill.Domain.Groups;

namespace TrainDrill.Infrastructure.Persistence.Queries;

internal sealed class GroupQueries(TrainDrillDbContext db) : IGroupQueries
{
    public async Task<IReadOnlyList<GroupDto>> ListAsync(CancellationToken ct)
    {
        return await ToDto(db.Groups.OrderBy(g => g.Name)).ToListAsync(ct);
    }

    public Task<GroupDto?> GetAsync(Guid id, CancellationToken ct)
    {
        return ToDto(db.Groups.Where(g => g.Id == id)).FirstOrDefaultAsync(ct);
    }

    private IQueryable<GroupDto> ToDto(IQueryable<Group> groups)
    {
        return groups.AsNoTracking()
            .Select(g => new GroupDto(g.Id, g.Name, g.Description, db.Notifiers.Count(n => n.GroupId == g.Id)));
    }
}
