using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class ClientService : IClientService
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;
    private readonly ClientRules _clientRules;

    public ClientService(SalonPos_Backend.Data.DbContext dbContext, ClientRules clientRules)
    {
        _dbContext = dbContext;
        _clientRules = clientRules;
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
        var normalizedName = _clientRules.NormalizeFullName(client.FullName);
        var normalizedPhone = _clientRules.ValidateAndNormalizePhone(client.Phone);
        var normalizedEmail = _clientRules.ValidateAndNormalizeEmail(client.Email);

        await EnsureClientIsUniqueAsync(normalizedName, normalizedEmail, normalizedPhone);

        client.FullName = normalizedName;
        client.Phone = normalizedPhone;
        client.Email = normalizedEmail;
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

        var normalizedName = _clientRules.NormalizeFullName(client.FullName);
        var normalizedPhone = _clientRules.ValidateAndNormalizePhone(client.Phone);
        var normalizedEmail = _clientRules.ValidateAndNormalizeEmail(client.Email);

        await EnsureClientIsUniqueAsync(normalizedName, normalizedEmail, normalizedPhone, id);

        existing.FullName = normalizedName;
        existing.Phone = normalizedPhone;
        existing.Email = normalizedEmail;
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

        var hasAppointments = await _dbContext.Appointments.AnyAsync(a => a.ClientId == id);
        if (hasAppointments)
        {
            throw new DomainRuleException("No se puede eliminar el cliente porque tiene citas o historial registrado. Desactivelo en su lugar.");
        }

        _dbContext.Clients.Remove(existing);
        await _dbContext.SaveChangesAsync();
    }

    private async Task EnsureClientIsUniqueAsync(
        string normalizedName,
        string normalizedEmail,
        string normalizedPhone,
        int? excludeId = null)
    {
        var lowerName = normalizedName.ToLower();
        var nameExists = await _dbContext.Clients.AnyAsync(c =>
            c.FullName.ToLower() == lowerName &&
            (!excludeId.HasValue || c.Id != excludeId.Value));

        if (nameExists)
        {
            throw new DomainRuleException("Ya existe un cliente registrado con ese nombre completo.");
        }

        var emailExists = await _dbContext.Clients.AnyAsync(c =>
            c.Email.ToLower() == normalizedEmail &&
            (!excludeId.HasValue || c.Id != excludeId.Value));

        if (emailExists)
        {
            throw new DomainRuleException("Ya existe un cliente registrado con ese correo electronico.");
        }

        var phoneExists = await _dbContext.Clients.AnyAsync(c =>
            c.Phone == normalizedPhone &&
            (!excludeId.HasValue || c.Id != excludeId.Value));

        if (phoneExists)
        {
            throw new DomainRuleException("Ya existe un cliente registrado con ese numero de telefono.");
        }
    }
}