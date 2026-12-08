using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Data.Mappings;

public class AppointmentDetailConfiguration : IEntityTypeConfiguration<AppointmentDetail>
{
    public void Configure(EntityTypeBuilder<AppointmentDetail> builder)
    {
        builder.ToTable("AppointmentDetails");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.UnitPrice).HasColumnType("decimal(10,2)");
        builder.Property(d => d.Subtotal).HasColumnType("decimal(10,2)");

        builder.HasOne(d => d.Appointment)
            .WithMany(a => a.Details)
            .HasForeignKey(d => d.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.Service)
            .WithMany(s => s.AppointmentDetails)
            .HasForeignKey(d => d.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}