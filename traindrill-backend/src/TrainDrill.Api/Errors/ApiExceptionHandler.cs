using Microsoft.AspNetCore.Diagnostics;
using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Common;

namespace TrainDrill.Api.Errors;

internal sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        int? status = exception switch
        {
            InvalidValueException => StatusCodes.Status400BadRequest,
            InvalidCredentialsException => StatusCodes.Status401Unauthorized,
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            _ => null
        };
        if (status is null)
        {
            return false;
        }

        // The framework logs only the exceptions this handler doesn't map.
        logger.LogDebug(exception, "Request failed with status {Status}", status);

        // IProblemDetailsService alone writes nothing when the Accept header excludes JSON, as in Swagger UI.
        await Results.Problem(exception.Message, statusCode: status).ExecuteAsync(context);
        return true;
    }
}
