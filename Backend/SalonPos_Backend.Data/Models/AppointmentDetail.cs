namespace SalonPos_Backend.Data.Models;

public class AppointmentDetail
{
    public int Id { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }

    public int AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }

    public int ServiceId { get; set; }
    public Service? Service { get; set; }
}