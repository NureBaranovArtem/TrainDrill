namespace TrainDrill.Domain.Common;

public sealed class InvalidValueException(string message) : Exception(message);

public sealed class ConflictException(string message, Exception? innerException = null)
    : Exception(message, innerException);
