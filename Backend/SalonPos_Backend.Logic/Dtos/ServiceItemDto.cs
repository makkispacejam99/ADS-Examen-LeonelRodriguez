using System.ComponentModel.DataAnnotations;

namespace SalonPos_Backend.Logic.DTOs;

public class ServiceResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalWithTax { get; set; }
    public string Currency { get; set; } = "L.";
    public int DurationMinutes { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CreateServiceDto
{
    [Required(ErrorMessage = "El nombre del servicio es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre del servicio debe tener entre 3 y 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripcion del servicio es obligatoria.")]
    [StringLength(250, MinimumLength = 5, ErrorMessage = "La descripcion debe tener entre 5 y 250 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 999999.99, ErrorMessage = "El precio debe ser mayor a L. 0.00.")]
    public decimal Price { get; set; }

    [Range(10, 480, ErrorMessage = "La duracion debe estar entre 10 y 480 minutos.")]
    public int DurationMinutes { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoria valida.")]
    public int CategoryId { get; set; }
}

public class UpdateServiceDto : CreateServiceDto
{
    public bool IsActive { get; set; } = true;
}