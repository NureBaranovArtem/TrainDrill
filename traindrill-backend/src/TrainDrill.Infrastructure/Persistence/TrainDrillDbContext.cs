using Microsoft.EntityFrameworkCore;
using TrainDrill.Domain.Administration;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Groups;
using TrainDrill.Domain.Notifiers;
using TrainDrill.Domain.Users;

namespace TrainDrill.Infrastructure.Persistence;

public sealed class TrainDrillDbContext(DbContextOptions<TrainDrillDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Notifier> Notifiers => Set<Notifier>();
    public DbSet<Drill> Drills => Set<Drill>();
    public DbSet<AlertCommand> AlertCommands => Set<AlertCommand>();
    public DbSet<DeviceEvent> DeviceEvents => Set<DeviceEvent>();
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<AuditEntry> AuditLog => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TrainDrillDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<UserRole>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<DrillType>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<DrillStatus>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<AlertCommandStatus>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<DeviceEventType>().HaveConversion<string>().HaveMaxLength(20);
    }
}
