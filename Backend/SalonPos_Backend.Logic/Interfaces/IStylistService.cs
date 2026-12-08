using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IStylistService
{
    Task<IEnumerable<Stylist>> GetAllAsync(string? search = null);
    Task<Stylist> GetByIdAsync(int id);
    Task<Stylist> CreateAsync(Stylist stylist);
    Task<Stylist> UpdateAsync(int id, Stylist stylist);
    Task DeleteAsync(int id);
}