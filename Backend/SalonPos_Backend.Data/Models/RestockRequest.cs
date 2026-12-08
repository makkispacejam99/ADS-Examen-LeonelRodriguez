namespace SalonPos_Backend.Data.Models;

public class RestockRequest
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public string Status { get; set; } = "Pendiente";
    public string Notes { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; } = DateTime.Now;
    public DateTime? ReceivedAt { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
}