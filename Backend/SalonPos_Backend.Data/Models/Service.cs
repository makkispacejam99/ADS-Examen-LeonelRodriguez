namespace SalonPos_Backend.Data.Models;

public class Service : ISeedEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; } = true;

    public int ServiceCategoryId { get; set; }
    public Category? ServiceCategory { get; set; }

    public ICollection<AppointmentDetail> AppointmentDetails { get; set; } = new List<AppointmentDetail>();
}