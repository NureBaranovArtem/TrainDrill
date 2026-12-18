using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Infrastructure.Persistence.Configurations;

internal sealed class DeviceEventConfiguration : IEntityTypeConfiguration<DeviceEvent>
{
    public void Configure(EntityTypeBuilder<DeviceEvent> builder)
    {
        builder.HasIndex(e => new { e.NotifierId, e.ServerTime });
        builder.HasOne<Notifier>().WithMany().HasForeignKey(e => e.NotifierId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Drill>().WithMany().HasForeignKey(e => e.DrillId).OnDelete(DeleteBehavior.Restrict);
    }
}
