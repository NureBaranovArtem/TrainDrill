using Microsoft.Extensions.DependencyInjection;
using TrainDrill.Application.Administration;
using TrainDrill.Application.Auth;
using TrainDrill.Application.Devices;
using TrainDrill.Application.Drills;
using TrainDrill.Application.Groups;
using TrainDrill.Application.Notifiers;
using TrainDrill.Application.Summaries;
using TrainDrill.Application.Users;

namespace TrainDrill.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services
            .AddScoped<LoginHandler>()
            .AddScoped<CreateUserHandler>()
            .AddScoped<UpdateUserHandler>()
            .AddScoped<DeleteUserHandler>()
            .AddScoped<SeedAdminHandler>()
            .AddScoped<CreateGroupHandler>()
            .AddScoped<UpdateGroupHandler>()
            .AddScoped<DeleteGroupHandler>()
            .AddScoped<RegisterNotifierHandler>()
            .AddScoped<UpdateNotifierHandler>()
            .AddScoped<DeleteNotifierHandler>()
            .AddScoped<ReplaceDeviceKeyHandler>()
            .AddScoped<CreateDrillHandler>()
            .AddScoped<UpdateDrillHandler>()
            .AddScoped<DeleteDrillHandler>()
            .AddScoped<StartDrillHandler>()
            .AddScoped<CancelDrillHandler>()
            .AddScoped<CompleteDrillHandler>()
            .AddScoped<HeartbeatHandler>()
            .AddScoped<GetDeviceCommandHandler>()
            .AddScoped<ReportDeliveredHandler>()
            .AddScoped<ConfirmAlertHandler>()
            .AddScoped<SummaryGenerator>()
            .AddScoped<WriteSummaryHandler>()
            .AddScoped<RegenerateSummaryHandler>()
            .AddScoped<RequestRebootHandler>()
            .AddScoped<UpdateSettingsHandler>();
    }
}
