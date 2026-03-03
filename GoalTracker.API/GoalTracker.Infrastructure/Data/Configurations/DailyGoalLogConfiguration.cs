using GoalTracker.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoalTracker.Infrastructure.Data.Configurations
{
    public class DailyGoalLogConfiguration
    {
        public void Configure(EntityTypeBuilder<DailyGoalLog> builder)
        {
            builder.HasKey(g => g.Id);

            builder.Property(d => d.Date)
                .IsRequired();

            builder.Property(d => d.Notes)
                .HasMaxLength(1000);

            builder.Property(d => d.Rating)
                .IsRequired();

            builder.HasOne(d => d.Goal)
                .WithMany(g => g.DailyLogs)
                .HasForeignKey(d => d.GoalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(d => d.GoalId);
            builder.HasIndex(d => new { d.GoalId, d.Date })
                .IsUnique();

        }
    }
}
