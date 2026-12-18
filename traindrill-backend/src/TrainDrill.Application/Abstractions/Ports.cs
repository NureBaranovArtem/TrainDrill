namespace TrainDrill.Application.Abstractions;

public interface IUnitOfWork
{
    /// <summary>Saves everything in one transaction. Constraint and concurrency errors become a ConflictException.</summary>
    Task SaveChangesAsync(CancellationToken ct);
}

public interface ICurrentUser
{
    Guid Id { get; }
}

public interface IAuditLog
{
    void Record(string action, string entity, Guid entityId);
}

public interface ISystemSettings
{
    Task<SystemSettings> GetAsync(CancellationToken ct);
}

public sealed record SystemSettings(
    int DefaultDeadlineSeconds,
    int DefaultThresholdPercent,
    double TemperatureWarningCelsius,
    int OnlineTimeoutSeconds);

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string passwordHash, string password);
}

public interface IDeviceKeyService
{
    string Generate();
    string Hash(string deviceKey);
}
