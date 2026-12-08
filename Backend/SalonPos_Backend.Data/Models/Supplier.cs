namespace SalonPos_Backend.Data.Models;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<RestockRequest> RestockRequests { get; set; } = new List<RestockRequest>();
}