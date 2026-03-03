using GoalTracker.Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GoalTracker.Infrastructure.Data.Configurations
{
    public class UserConfiguration
    {
        public void configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);


            builder.Property(u => u.FirstName)
                 .IsRequired()
                 .HasMaxLength(100);

            builder.Property(u => u.LastName)
                 .IsRequired()
                 .HasMaxLength(100);

            builder.HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
