using System.ComponentModel.DataAnnotations;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Drills;
using TrainDrill.Application.Groups;
using TrainDrill.Application.Notifiers;
using TrainDrill.Application.Users;
using TrainDrill.Domain.Drills;

namespace TrainDrill.Application.Administration;

/// <param name="DefaultDeadlineSeconds">60–900. Used when a drill is created without a deadline.</param>
/// <param name="DefaultThresholdPercent">1–100. Used when a drill is created without a threshold.</param>
/// <param name="TemperatureWarningCelsius">From this temperature a notifier is shown as overheating.</param>
/// <param name="OnlineTimeoutSeconds">A notifier is online if its last heartbeat is no older than this.</param>
public sealed record UpdateSettingsRequest(
    [Required, Range(Drill.MinDeadlineSeconds, Drill.MaxDeadlineSeconds)] int? DefaultDeadlineSeconds,
    [Required, Range(Drill.MinThresholdPercent, Drill.MaxThresholdPercent)] int? DefaultThresholdPercent,
    [Required, Range(0.0, 125.0)] double? TemperatureWarningCelsius,
    [Required, Range(30, 3600)] int? OnlineTimeoutSeconds);

/// <param name="EntityId">Null when the action isn't about one record, such as changing the settings.</param>
public sealed record AuditEntryDto(
    long Id,
    Guid UserId,
    string UserEmail,
    string Action,
    string Entity,
    Guid? EntityId,
    DateTimeOffset Time);

public sealed record AlertCommandDto(
    Guid Id,
    Guid DrillId,
    Guid NotifierId,
    Guid GroupId,
    AlertCommandStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? DeliveredAt,
    DateTimeOffset? ConfirmedAt,
    double? TemperatureAtConfirm);

/// <summary>All data except password and device key hashes.</summary>
/// <param name="DeviceEvents">Streamed from the database, because there can be millions.</param>
public sealed record DataExport(
    DateTimeOffset ExportedAt,
    SystemSettings Settings,
    IReadOnlyList<UserDto> Users,
    IReadOnlyList<GroupDto> Groups,
    IReadOnlyList<NotifierDto> Notifiers,
    IReadOnlyList<DrillDto> Drills,
    IReadOnlyList<AlertCommandDto> AlertCommands,
    IReadOnlyList<AuditEntryDto> AuditLog,
    IAsyncEnumerable<DeviceEventDto> DeviceEvents);

public interface IAdministrationQueries
{
    Task<IReadOnlyList<AuditEntryDto>> GetAuditLogAsync(int? limit, CancellationToken ct);
    Task<DataExport> ExportAsync(CancellationToken ct);
}
