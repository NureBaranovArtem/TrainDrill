using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TrainDrill.Application.Abstractions;
using TrainDrill.Application.Auth;
using TrainDrill.Application.Drills;
using TrainDrill.Application.Groups;
using TrainDrill.Application.Notifiers;
using TrainDrill.Application.Users;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Groups;
using TrainDrill.Domain.Notifiers;
using TrainDrill.Domain.Users;
using TrainDrill.Infrastructure.Persistence;
using TrainDrill.Infrastructure.Persistence.Queries;
using TrainDrill.Infrastructure.Persistence.Repositories;
using TrainDrill.Infrastructure.Security;

namespace TrainDrill.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TrainDrillDbContext>(o => o.UseNpgsql(configuration.GetConnectionString("Default")));
        services.AddOptions<JwtOptions>().Bind(configuration.GetSection("Jwt")).ValidateDataAnnotations().ValidateOnStart();

        return services
            .AddSingleton(TimeProvider.System)
            .AddSingleton<IPasswordHasher, PasswordHasher>()
            .AddSingleton<IDeviceKeyService, DeviceKeyService>()
            .AddSingleton<ITokenIssuer, JwtTokenIssuer>()
            .AddScoped<IUnitOfWork, UnitOfWork>()
            .AddScoped<IAuditLog, AuditLog>()
            .AddScoped<ISystemSettings, SystemSettingsStore>()
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IGroupRepository, GroupRepository>()
            .AddScoped<INotifierRepository, NotifierRepository>()
            .AddScoped<IDrillRepository, DrillRepository>()
            .AddScoped<IUserQueries, UserQueries>()
            .AddScoped<IGroupQueries, GroupQueries>()
            .AddScoped<INotifierQueries, NotifierQueries>()
            .AddScoped<IDrillQueries, DrillQueries>();
    }

    /// <summary>Applies migrations if <c>Database:MigrateOnStartup</c> is set, then creates the first admin if needed.</summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();

        if (configuration.GetValue<bool>("Database:MigrateOnStartup"))
            await scope.ServiceProvider.GetRequiredService<TrainDrillDbContext>().Database.MigrateAsync();

        var seeded = await scope.ServiceProvider.GetRequiredService<SeedAdminHandler>()
            .HandleAsync(configuration["Seed:AdminEmail"], configuration["Seed:AdminPassword"], CancellationToken.None);
        if (!seeded)
            scope.ServiceProvider.GetRequiredService<ILogger<TrainDrillDbContext>>()
                .LogWarning("There are no users. Set Seed__AdminEmail and Seed__AdminPassword to create the first admin.");
    }
}
