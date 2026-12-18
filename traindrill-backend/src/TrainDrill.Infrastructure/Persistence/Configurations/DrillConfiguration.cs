using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainDrill.Domain.Drills;
using TrainDrill.Domain.Groups;
using TrainDrill.Domain.Users;

namespace TrainDrill.Infrastructure.Persistence.Configurations;

internal sealed class DrillConfiguration : IEntityTypeConfiguration<Drill>
{
    public void Configure(EntityTypeBuilder<Drill> builder)
    {
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Comment).HasMaxLength(1000);
        builder.Property<uint>("Version").IsRowVersion(); // maps to PostgreSQL's xmin
        builder.HasIndex(d => new { d.Status, d.EndedAt });
        builder.HasOne<User>().WithMany().HasForeignKey(d => d.CreatedById).OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(d => d.Result, result =>
        {
            // Without explicit names the columns would be called "Result_Passed" and so on.
            result.Property(r => r.Passed).HasColumnName(nameof(DrillResult.Passed));
            result.Property(r => r.Total).HasColumnName(nameof(DrillResult.Total));
            result.Property(r => r.Confirmed).HasColumnName(nameof(DrillResult.Confirmed));
            result.Property(r => r.ConfirmedPercent).HasColumnName(nameof(DrillResult.ConfirmedPercent));
            result.Property(r => r.AvgDeliveryMs).HasColumnName(nameof(DrillResult.AvgDeliveryMs));
            result.Property(r => r.MinDeliveryMs).HasColumnName(nameof(DrillResult.MinDeliveryMs));
            result.Property(r => r.MaxDeliveryMs).HasColumnName(nameof(DrillResult.MaxDeliveryMs));
            result.Property(r => r.AvgReactionMs).HasColumnName(nameof(DrillResult.AvgReactionMs));
            result.Property(r => r.MinReactionMs).HasColumnName(nameof(DrillResult.MinReactionMs));
            result.Property(r => r.MaxReactionMs).HasColumnName(nameof(DrillResult.MaxReactionMs));
        });

        builder.OwnsMany(d => d.Groups, groups =>
        {
            groups.ToTable("DrillGroups");
            groups.WithOwner().HasForeignKey("DrillId");
            groups.HasKey("DrillId", nameof(DrillGroup.GroupId));
            groups.Property(g => g.GroupId).ValueGeneratedNever();
            groups.HasOne<Group>().WithMany().HasForeignKey(g => g.GroupId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Navigation(d => d.Groups).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
