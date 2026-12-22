using System.ComponentModel.DataAnnotations;

namespace TrainDrill.Application.Notifiers;

public sealed record RegisterNotifierRequest(
    [Required, MaxLength(100)] string Name,
    [Required, MaxLength(200)] string Location,
    [Required] Guid? GroupId,
    [Required, MaxLength(200)] string ResponsibleName,
    [Required, Phone, MaxLength(30)] string ResponsiblePhone);

public sealed record UpdateNotifierRequest(
    [Required, MaxLength(100)] string Name,
    [Required, MaxLength(200)] string Location,
    [Required] Guid? GroupId,
    [Required, MaxLength(200)] string ResponsibleName,
    [Required, Phone, MaxLength(30)] string ResponsiblePhone,
    [Required] bool? IsEnabled);

/// <param name="DeviceKey">Shown only in this response; the server keeps just its hash.</param>
public sealed record DeviceKeyResponse(Guid Id, string DeviceKey);

public sealed record NotifierDto(
    Guid Id,
    string Name,
    string Location,
    Guid GroupId,
    string ResponsibleName,
    string ResponsiblePhone,
    bool IsEnabled,
    DateTimeOffset? LastSeenAt,
    double? LastTemperature);

public interface INotifierQueries
{
    Task<IReadOnlyList<NotifierDto>> ListAsync(CancellationToken ct);
    Task<NotifierDto?> GetAsync(Guid id, CancellationToken ct);
}
