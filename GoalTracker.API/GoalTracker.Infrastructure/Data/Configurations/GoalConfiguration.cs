using GoalTracker.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoalTracker.Infrastructure.Data.Configurations
{
    public class GoalConfiguration
    {
        public void Configure(EntityTypeBuilder<Goal> builder)
        {
            builder.HasKey(g => g.Id);

            builder.Property(g => g.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(g => g.Description)
                .HasMaxLength(500);

            builder.Property(g => g.CurrentStreak)
                .HasDefaultValue(0);

            builder.Property(g => g.BestStreak)
                .HasDefaultValue(0);

            builder.Property(g => g.IsActive)
                .HasDefaultValue(true);

            builder.HasOne(g => g.User)
                .WithMany(u => u.Goals)
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(g => g.DailyLogs)
                .WithOne(dl => dl.Goal)
                .HasForeignKey(dl => dl.GoalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(g => g.UserId);
            builder.HasIndex(g => new { g.UserId, g.IsActive });
        }
    }
}
