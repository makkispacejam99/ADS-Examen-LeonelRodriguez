using System.ComponentModel.DataAnnotations;

namespace SalonPos_Backend.Logic.DTOs;

public class StylistResponseDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CreateStylistDto
{
    [Required(ErrorMessage = "El nombre del estilista es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre del estilista debe tener entre 3 y 100 caracteres.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especialidad del estilista es obligatoria.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "La especialidad debe tener entre 3 y 100 caracteres.")]
    public string Specialty { get; set; } = string.Empty;
}

public class UpdateStylistDto : CreateStylistDto
{
    public bool IsActive { get; set; } = true;
}