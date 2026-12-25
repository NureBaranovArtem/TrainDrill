using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Groups;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Infrastructure.Persistence.Configurations;

internal sealed class AlertCommandConfiguration : IEntityTypeConfiguration<AlertCommand>
{
    public const string ActiveNotifierIndex = "IX_AlertCommands_NotifierId_Active";

    public void Configure(EntityTypeBuilder<AlertCommand> builder)
    {
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property<uint>("Version").IsRowVersion(); // maps to PostgreSQL's xmin
        builder.HasIndex(c => new { c.DrillId, c.NotifierId }).IsUnique();

        // A notifier can't be in two drills at once, even if two starts race.
        builder.HasIndex(c => c.NotifierId).IsUnique()
            .HasDatabaseName(ActiveNotifierIndex)
            .HasFilter("\"Status\" IN ('Pending', 'Delivered')");

        builder.HasOne<Drill>().WithMany().HasForeignKey(c => c.DrillId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Notifier>().WithMany().HasForeignKey(c => c.NotifierId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Group>().WithMany().HasForeignKey(c => c.GroupId).OnDelete(DeleteBehavior.Restrict);
    }
}
