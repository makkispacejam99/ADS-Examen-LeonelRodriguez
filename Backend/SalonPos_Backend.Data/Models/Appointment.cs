namespace SalonPos_Backend.Data.Models;

public class Appointment
{
    public int Id { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = "Programada";
    public decimal TotalAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string? CancellationReason { get; set; }
    public string? CancellationNotes { get; set; }
    public int? CancelledByUserId { get; set; }
    public User? CancelledByUser { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public int StylistId { get; set; }
    public Stylist Stylist { get; set; } = null!;
    public int? UserId { get; set; }
    public User? User { get; set; }
    public ICollection<AppointmentDetail> Details { get; set; } = new List<AppointmentDetail>();
}