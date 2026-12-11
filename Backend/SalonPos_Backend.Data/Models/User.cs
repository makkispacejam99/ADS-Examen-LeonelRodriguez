namespace SalonPos_Backend.Data.Models;

public class User : ISeedEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public int? StylistId { get; set; }
    public Stylist? Stylist { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
