using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.OpenApi;
using TrainDrill.Api.Auth;
using TrainDrill.Api.Errors;
using TrainDrill.Application;
using TrainDrill.Application.Auth;
using TrainDrill.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddTrainDrillAuth();
builder.Services.AddProblemDetails(o =>
{
    if (!builder.Environment.IsDevelopment())
    {
        return;
    }

    o.CustomizeProblemDetails = context =>
    {
        var error = context.HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;
        var debugInfo = context.ProblemDetails.Status == StatusCodes.Status500InternalServerError
            ? error?.ToString()
            : error?.InnerException?.GetBaseException().Message;
        if (debugInfo is not null)
        {
            context.ProblemDetails.Extensions["exception"] = debugInfo;
        }
    };
});
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});
builder.Services.AddSwaggerGen(o =>
{
    foreach (var assembly in new[] { typeof(Program).Assembly, typeof(LoginRequest).Assembly })
    {
        o.IncludeXmlComments(assembly, includeControllerXmlComments: true);
    }

    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Token from POST /api/auth/login"
    });
    o.AddSecurityDefinition(DeviceKeyAuthenticationHandler.SchemeName, new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Name = DeviceKeyAuthenticationHandler.HeaderName,
        Description = "Key returned when a notifier is registered"
    });

    // Two separate requirements mean "either one".
    foreach (var scheme in new[] { "Bearer", DeviceKeyAuthenticationHandler.SchemeName })
    {
        o.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(scheme, document)] = []
        });
    }
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.Services.InitializeDatabaseAsync(app.Configuration);
await app.RunAsync();
