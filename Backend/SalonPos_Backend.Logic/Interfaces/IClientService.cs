using SalonPos_Backend.Data.Models;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IClientService
{
    Task<IEnumerable<Client>> GetAllAsync(string? search = null);
    Task<Client> GetByIdAsync(int id);
    Task<Client> CreateAsync(Client client);
    Task<Client> UpdateAsync(int id, Client client);
    Task DeleteAsync(int id);
}