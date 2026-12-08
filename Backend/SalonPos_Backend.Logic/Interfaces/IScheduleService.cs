using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IScheduleService
{
    Task<IEnumerable<Schedule>> GetAllAsync(int? stylistId = null);
    Task<Schedule> GetByIdAsync(int id);
    Task<Schedule> CreateAsync(Schedule schedule);
    Task<Schedule> UpdateAsync(int id, Schedule schedule);
    Task DeleteAsync(int id);
}