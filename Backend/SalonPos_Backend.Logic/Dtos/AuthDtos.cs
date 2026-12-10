namespace SalonPos_Backend.Logic.Dtos;

public sealed class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public sealed class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserSummaryDto User { get; set; } = new();
}

public sealed class UserSummaryDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? StylistId { get; set; }
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; }
}

public sealed class CreateUserRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "Recepcion";
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class DeleteUserRequestDto
{
    public string Password { get; set; } = string.Empty;
}

public sealed class UpdateUserRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Recepcion";
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public string? NewPassword { get; set; }
}