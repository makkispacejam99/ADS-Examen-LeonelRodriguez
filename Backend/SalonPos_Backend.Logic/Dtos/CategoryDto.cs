using System.ComponentModel.DataAnnotations;

namespace SalonPos_Backend.Logic.DTOs;

public class ServiceCategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class CreateServiceCategoryDto
{
    [Required(ErrorMessage = "El nombre de la categoria es obligatorio.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre de la categoria debe tener entre 3 y 80 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripcion de la categoria es obligatoria.")]
    [StringLength(250, MinimumLength = 5, ErrorMessage = "La descripcion debe tener entre 5 y 250 caracteres.")]
    public string Description { get; set; } = string.Empty;
}

public class UpdateServiceCategoryDto : CreateServiceCategoryDto
{
}
