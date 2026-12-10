using SalonPos_Backend.Logic.Dtos;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IUserService
{
    Task<List<UserSummaryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserSummaryDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<UserSummaryDto> CreateAsync(CreateUserRequestDto request, CancellationToken cancellationToken = default);
    Task<UserSummaryDto> UpdateAsync(int id, UpdateUserRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, DeleteUserRequestDto request, int currentUserId, CancellationToken cancellationToken = default);
}