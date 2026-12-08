using System.ComponentModel.DataAnnotations;

namespace SalonPos_Backend.Logic.DTOs;

public class ScheduleResponseDto
{
    public int Id { get; set; }
    public int StylistId { get; set; }
    public string StylistName { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
}

public class CreateScheduleDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un estilista valido.")]
    public int StylistId { get; set; }

    [Required(ErrorMessage = "El dia de la semana es obligatorio.")]
    [StringLength(25, MinimumLength = 3, ErrorMessage = "El dia de la semana debe tener entre 3 y 25 caracteres.")]
    public string DayOfWeek { get; set; } = string.Empty;

    [Required(ErrorMessage = "La hora de inicio es obligatoria.")]
    public string StartTime { get; set; } = string.Empty;

    [Required(ErrorMessage = "La hora de fin es obligatoria.")]
    public string EndTime { get; set; } = string.Empty;
}

public class UpdateScheduleDto : CreateScheduleDto
{
}