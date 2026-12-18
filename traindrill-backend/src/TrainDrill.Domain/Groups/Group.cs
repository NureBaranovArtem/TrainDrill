using TrainDrill.Domain.Common;

namespace TrainDrill.Domain.Groups;

public sealed class Group
{
    private Group() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    public static Group Create(string name, string? description)
    {
        var group = new Group { Id = Guid.CreateVersion7() };
        group.Update(name, description);
        return group;
    }

    public void Update(string name, string? description)
    {
        Name = Guard.Required(name, "Name");
        Description = description;
    }
}
