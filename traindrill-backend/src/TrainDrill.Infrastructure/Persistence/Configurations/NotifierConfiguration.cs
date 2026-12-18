using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainDrill.Domain.Groups;
using TrainDrill.Domain.Notifiers;

namespace TrainDrill.Infrastructure.Persistence.Configurations;

internal sealed class NotifierConfiguration : IEntityTypeConfiguration<Notifier>
{
    public void Configure(EntityTypeBuilder<Notifier> builder)
    {
        builder.Property(n => n.Id).ValueGeneratedNever();
        builder.Property(n => n.Name).HasMaxLength(100);
        builder.Property(n => n.Location).HasMaxLength(200);
        builder.Property(n => n.ResponsibleName).HasMaxLength(200);
        builder.Property(n => n.ResponsiblePhone).HasMaxLength(30);
        builder.Property(n => n.DeviceKeyHash).HasMaxLength(64);
        builder.HasIndex(n => n.DeviceKeyHash).IsUnique();
        builder.HasOne<Group>().WithMany().HasForeignKey(n => n.GroupId).OnDelete(DeleteBehavior.Restrict);
    }
}
