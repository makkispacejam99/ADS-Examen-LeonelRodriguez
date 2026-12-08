namespace SalonPos_Backend.Data.Models;

public class Schedule
{
    public int Id { get; set; }
    public int StylistId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; } = true;
    public Stylist? Stylist { get; set; }
}