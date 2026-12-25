using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Administration;
using TrainDrill.Domain.Users;

namespace TrainDrill.Api.Controllers;

/// <summary>System settings, audit log and data export. Admins only.</summary>
[ApiController]
[Route("api")]
[Authorize(Roles = nameof(UserRole.Admin))]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public sealed class AdministrationController(IAdministrationQueries queries) : ControllerBase
{
    /// <summary>Returns the system settings.</summary>
    [HttpGet("settings")]
    [ProducesResponseType<SystemSettings>(StatusCodes.Status200OK)]
    public async Task<SystemSettings> GetSettings([FromServices] ISystemSettings settings, CancellationToken ct)
    {
        return await settings.GetAsync(ct);
    }

    /// <summary>Changes the system settings. They apply at once, without a restart.</summary>
    [HttpPut("settings")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateSettings(
        UpdateSettingsRequest request,
        [FromServices] UpdateSettingsHandler handler,
        CancellationToken ct)
    {
        await handler.HandleAsync(request, ct);
        return NoContent();
    }

    /// <summary>Lists what admins and organisers changed, newest first.</summary>
    /// <param name="limit">How many entries to return, 1–1000.</param>
    [HttpGet("audit-log")]
    [ProducesResponseType<IReadOnlyList<AuditEntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IReadOnlyList<AuditEntryDto>> GetAuditLog(
        CancellationToken ct,
        [Range(1, 1000)] int limit = 100)
    {
        return await queries.GetAuditLogAsync(limit, ct);
    }

    /// <summary>Exports all data as a JSON file, without password and device key hashes.</summary>
    [HttpGet("admin/export")]
    [ProducesResponseType<DataExport>(StatusCodes.Status200OK)]
    public async Task<DataExport> Export(CancellationToken ct)
    {
        var export = await queries.ExportAsync(ct);
        Response.Headers.ContentDisposition =
            $"attachment; filename=\"traindrill-{export.ExportedAt:yyyyMMdd-HHmmss}.json\"";
        return export;
    }
}
