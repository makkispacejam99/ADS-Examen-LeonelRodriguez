namespace SalonPos_Backend.Data.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string PaymentMethod { get; set; } = "Efectivo";
    public string? PaymentReference { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountReceived { get; set; }
    public decimal ChangeAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int? AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public ICollection<SaleDetail> Details { get; set; } = new List<SaleDetail>();
}