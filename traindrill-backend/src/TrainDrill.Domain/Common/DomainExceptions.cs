namespace TrainDrill.Domain.Common;

/// <summary>A value is out of range or malformed.</summary>
public sealed class InvalidValueException(string message) : Exception(message);

/// <summary>The action is not allowed in the current state, or clashes with other data.</summary>
public sealed class ConflictException(string message) : Exception(message);
