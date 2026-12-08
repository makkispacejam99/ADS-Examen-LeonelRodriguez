using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IServiceItemService
{
    Task<IEnumerable<Service>> GetAllAsync(int? categoryId = null, string? search = null);
    Task<Service> GetByIdAsync(int id);
    Task<Service> CreateAsync(Service service);
    Task<Service> UpdateAsync(int id, Service service);
    Task DeleteAsync(int id);
}
