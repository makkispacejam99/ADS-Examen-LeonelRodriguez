namespace SalonPos_Backend.Data.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Insumo";
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SalePrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public ICollection<RestockRequest> RestockRequests { get; set; } = new List<RestockRequest>();
}