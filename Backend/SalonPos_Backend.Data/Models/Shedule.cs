namespace SalonPos_Backend.Data.Models;

public class Schedule
{
    public int Id { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; } = true;

    public int StylistId { get; set; }
    public Stylist? Stylist { get; set; }
}