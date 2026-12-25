namespace TrainDrill.Application.Abstractions;

public interface IUnitOfWork
{
    /// <summary>Constraint and concurrency errors become a ConflictException.</summary>
    Task SaveChangesAsync(CancellationToken ct);
}

public interface ICurrentUser
{
    Guid Id { get; }
}

public interface IAuditLog
{
    void Record(string action, string entity, Guid? entityId);
}

public interface ISystemSettings
{
    Task<SystemSettings> GetAsync(CancellationToken ct);
    Task UpdateAsync(SystemSettings settings, CancellationToken ct);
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

public interface ILlmClient
{
    /// <summary>Returns null if no API key is set. Throws if the call fails or takes too long.</summary>
    Task<string?> GenerateAsync(string instructions, string input, CancellationToken ct);
}
