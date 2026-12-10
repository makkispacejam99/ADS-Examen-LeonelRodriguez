using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Data.Mappings;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.FullName).IsRequired().HasMaxLength(120);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(120);
        builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);

        builder.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(u => u.Stylist)
            .WithMany()
            .HasForeignKey(u => u.StylistId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}