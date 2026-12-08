using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Data.Mappings;

public class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
{
    public void Configure(EntityTypeBuilder<Schedule> builder)
    {
        builder.ToTable("Schedules");
        builder.HasKey(sh => sh.Id);

        builder.Property(sh => sh.StylistId)
            .IsRequired();

        builder.Property(sh => sh.DayOfWeek)
            .IsRequired()
            .HasMaxLength(25);

        builder.Property(sh => sh.StartTime)
            .IsRequired();

        builder.Property(sh => sh.EndTime)
            .IsRequired();

        builder.Property(sh => sh.IsAvailable)
            .IsRequired();

        builder.HasOne(sh => sh.Stylist)
            .WithMany(s => s.Schedules)
            .HasForeignKey(sh => sh.StylistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}