namespace TrainDrill.Domain.Administration;

public sealed class Setting
{
    public required string Key { get; init; }
    public required string Value { get; set; }
}
