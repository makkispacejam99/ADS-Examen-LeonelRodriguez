using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Data.Mappings;

public class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
{
    public void Configure(EntityTypeBuilder<ServiceCategory> builder)
    {
        builder.ToTable("ServiceCategories");
        builder.HasKey(sc => sc.Id);
        builder.Property(sc => sc.Name).IsRequired().HasMaxLength(80);
        builder.Property(sc => sc.Description).HasMaxLength(200);
    }
}