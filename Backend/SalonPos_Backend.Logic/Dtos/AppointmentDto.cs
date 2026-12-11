using System.ComponentModel.DataAnnotations;

namespace SalonPos_Backend.Logic.DTOs;

public class AppointmentDetailItemDto
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public int DurationMinutes { get; set; }
}

public class AppointmentResponseDto
{
    public int Id { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string? CancellationReason { get; set; }
    public string? CancellationNotes { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int StylistId { get; set; }
    public string StylistName { get; set; } = string.Empty;
    public List<AppointmentDetailItemDto> Details { get; set; } = new();
}

public class CreateAppointmentServiceItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un servicio valido.")]
    public int ServiceId { get; set; }

    [Range(1, 50, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Quantity { get; set; } = 1;
}

public class CreateAppointmentDto
{
    [Required(ErrorMessage = "La fecha y hora de la cita son obligatorias.")]
    public DateTime AppointmentDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente valido.")]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un estilista valido.")]
    public int StylistId { get; set; }

    [StringLength(300, ErrorMessage = "Las notas no pueden superar los 300 caracteres.")]
    public string Notes { get; set; } = string.Empty;

    [MinLength(1, ErrorMessage = "Debe incluir al menos un servicio en la cita.")]
    public List<CreateAppointmentServiceItemDto> Services { get; set; } = new();
}

public class UpdateAppointmentStatusDto
{
    [Required(ErrorMessage = "El estado de la cita es obligatorio.")]
    [StringLength(40, ErrorMessage = "El estado no puede superar los 40 caracteres.")]
    public string Status { get; set; } = string.Empty;
}
