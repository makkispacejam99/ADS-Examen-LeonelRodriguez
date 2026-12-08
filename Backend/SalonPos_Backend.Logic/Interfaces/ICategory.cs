using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Logic.Interfaces;

public interface ICategory
{
    Task<IEnumerable<Category>> GetAllAsync(string? search = null);
    Task<Category> GetByIdAsync(int id);
    Task<Category> CreateAsync(Category category);
    Task<Category> UpdateAsync(int id, Category category);
    Task DeleteAsync(int id);
}
