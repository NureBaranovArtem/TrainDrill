namespace TrainDrill.Domain.Common;

internal static class Guard
{
    public static string Required(string? value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw new InvalidValueException($"{name} is required.") : value.Trim();

    public static int InRange(int value, int min, int max, string name) =>
        value < min || value > max ? throw new InvalidValueException($"{name} must be between {min} and {max}.") : value;
}
