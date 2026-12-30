using GymSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint("SessionCapacity", "Capacity BETWEEN 1 AND 25");
            tb.HasCheckConstraint("SessionEndDate", "EndDate > StartDate");
        });

        builder.HasOne(x => x.Trainer)
            .WithMany(x => x.TrainerSessions)
            .HasForeignKey(x => x.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}