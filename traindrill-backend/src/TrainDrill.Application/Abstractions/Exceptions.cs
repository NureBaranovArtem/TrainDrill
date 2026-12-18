namespace TrainDrill.Application.Abstractions;

public sealed class NotFoundException(string entity, Guid id) : Exception($"{entity} {id} was not found.");

public sealed class InvalidCredentialsException() : Exception("Wrong email or password.");
