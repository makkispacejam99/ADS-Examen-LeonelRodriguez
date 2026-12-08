using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Data.Mappings;

public class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
{
    public void Configure(EntityTypeBuilder<Schedule> builder)
    {
        builder.ToTable("Schedules");
        builder.HasKey(sc => sc.Id);
        builder.Property(sc => sc.DayOfWeek).IsRequired();
        builder.Property(sc => sc.StartTime).IsRequired();
        builder.Property(sc => sc.EndTime).IsRequired();

        builder.HasOne(sc => sc.Stylist)
            .WithMany(st => st.Schedules)
            .HasForeignKey(sc => sc.StylistId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}