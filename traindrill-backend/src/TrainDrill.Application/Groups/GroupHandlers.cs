using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Groups;

namespace TrainDrill.Application.Groups;

public sealed class CreateGroupHandler(IGroupRepository groups, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task<Guid> HandleAsync(SaveGroupRequest request, CancellationToken ct)
    {
        var group = Group.Create(request.Name, request.Description);
        groups.Add(group);
        audit.Record("Group.Create", nameof(Group), group.Id);
        await unitOfWork.SaveChangesAsync(ct);
        return group.Id;
    }
}

public sealed class UpdateGroupHandler(IGroupRepository groups, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid id, SaveGroupRequest request, CancellationToken ct)
    {
        var group = await groups.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Group), id);
        group.Update(request.Name, request.Description);
        audit.Record("Group.Update", nameof(Group), id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}

public sealed class DeleteGroupHandler(IGroupRepository groups, IAuditLog audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(Guid id, CancellationToken ct)
    {
        var group = await groups.GetAsync(id, ct) ?? throw new NotFoundException(nameof(Group), id);
        groups.Remove(group);
        audit.Record("Group.Delete", nameof(Group), id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
