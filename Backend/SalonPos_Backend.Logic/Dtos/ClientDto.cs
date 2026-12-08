using System.ComponentModel.DataAnnotations;

namespace SalonPos_Backend.Logic.DTOs;

public class ClientResponseDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}

public class CreateClientDto
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "El nombre completo debe tener entre 2 y 120 caracteres.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El telefono es obligatorio.")]
    [StringLength(25, ErrorMessage = "El telefono no puede superar los 25 caracteres.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo electronico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo electronico no es valido.")]
    [StringLength(120, ErrorMessage = "El correo electronico no puede superar los 120 caracteres.")]
    public string Email { get; set; } = string.Empty;
}

public class UpdateClientDto : CreateClientDto
{
    public bool IsActive { get; set; } = true;
}