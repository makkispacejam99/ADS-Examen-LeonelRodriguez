using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class ClientService : IClientService
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;

    public ClientService(SalonPos_Backend.Data.DbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Client>> GetAllAsync(string? search = null)
    {
        var query = _dbContext.Clients.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.FullName.ToLower().Contains(term) ||
                c.Phone.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term));
        }

        return await query.OrderBy(c => c.FullName).ToListAsync();
    }

    public async Task<Client> GetByIdAsync(int id)
    {
        var client = await _dbContext.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client is null)
        {
            throw new EntityNotFoundException($"No se encontro el cliente con el id {id}.");
        }

        return client;
    }

    public async Task<Client> CreateAsync(Client client)
    {
        client.FullName = client.FullName.Trim();
        client.Phone = client.Phone.Trim();
        client.Email = client.Email.Trim();
        client.CreatedAt = DateTime.UtcNow;
        client.IsActive = true;

        _dbContext.Clients.Add(client);
        await _dbContext.SaveChangesAsync();
        return client;
    }

    public async Task<Client> UpdateAsync(int id, Client client)
    {
        var existing = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro el cliente con el id {id}.");
        }

        existing.FullName = client.FullName.Trim();
        existing.Phone = client.Phone.Trim();
        existing.Email = client.Email.Trim();
        existing.IsActive = client.IsActive;

        await _dbContext.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro el cliente con el id {id}.");
        }

        _dbContext.Clients.Remove(existing);
        await _dbContext.SaveChangesAsync();
    }
}