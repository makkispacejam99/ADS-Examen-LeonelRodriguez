namespace SalonPos_Backend.Data.Models;

public class Appointment
{
    public int Id { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = "Pending";
    public decimal TotalAmount { get; set; }
    public string Notes { get; set; } = string.Empty;

    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public int StylistId { get; set; }
    public Stylist? Stylist { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    public ICollection<AppointmentDetail> Details { get; set; } = new List<AppointmentDetail>();
}