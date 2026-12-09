using SalonPos_Backend.Logic.Dtos;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}