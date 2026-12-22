namespace TrainDrill.Domain.Common;

internal static class Guard
{
    public static string Required(string? value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidValueException($"{name} is required.");
        }

        return value.Trim();
    }

    public static int InRange(int value, int min, int max, string name)
    {
        if (value < min || value > max)
        {
            throw new InvalidValueException($"{name} must be between {min} and {max}.");
        }

        return value;
    }
}
