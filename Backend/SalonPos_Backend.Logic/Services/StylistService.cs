using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class StylistService : IStylistService
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;
    private readonly StylistRules _stylistRules;

    public StylistService(SalonPos_Backend.Data.DbContext dbContext, StylistRules stylistRules)
    {
        _dbContext = dbContext;
        _stylistRules = stylistRules;
    }

    public async Task<IEnumerable<Stylist>> GetAllAsync(string? search = null)
    {
        var query = _dbContext.Stylists.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s =>
                s.FullName.ToLower().Contains(term) ||
                s.Specialty.ToLower().Contains(term));
        }

        return await query.OrderBy(s => s.FullName).ToListAsync();
    }

    public async Task<Stylist> GetByIdAsync(int id)
    {
        var stylist = await _dbContext.Stylists
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (stylist is null)
        {
            throw new EntityNotFoundException($"No se encontro el estilista con el id {id}.");
        }

        return stylist;
    }

    public async Task<Stylist> CreateAsync(Stylist stylist)
    {
        var normalizedName = _stylistRules.NormalizeName(stylist.FullName);
        var normalizedSpecialty = _stylistRules.NormalizeSpecialty(stylist.Specialty);

        await EnsureStylistIsUniqueAsync(normalizedName);

        stylist.FullName = normalizedName;
        stylist.Specialty = normalizedSpecialty;
        stylist.IsActive = true;

        _dbContext.Stylists.Add(stylist);
        await _dbContext.SaveChangesAsync();
        return stylist;
    }

    public async Task<Stylist> UpdateAsync(int id, Stylist stylist)
    {
        var normalizedName = _stylistRules.NormalizeName(stylist.FullName);
        var normalizedSpecialty = _stylistRules.NormalizeSpecialty(stylist.Specialty);

        var existing = await _dbContext.Stylists.FirstOrDefaultAsync(s => s.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro el estilista con el id {id}.");
        }

        await EnsureStylistIsUniqueAsync(normalizedName, id);

        existing.FullName = normalizedName;
        existing.Specialty = normalizedSpecialty;
        existing.IsActive = stylist.IsActive;

        await _dbContext.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _dbContext.Stylists.FirstOrDefaultAsync(s => s.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro el estilista con el id {id}.");
        }

        var hasActiveAppointments = await _dbContext.Appointments
            .AnyAsync(a => a.StylistId == id && a.Status != "Cancelada");

        if (hasActiveAppointments)
        {
            throw new DomainRuleException("No se puede eliminar el estilista porque tiene citas activas registradas. Desactivelo en su lugar.");
        }

        var hasAnyAppointments = await _dbContext.Appointments
            .AnyAsync(a => a.StylistId == id);

        if (hasAnyAppointments)
        {
            throw new DomainRuleException("No se puede eliminar el estilista porque tiene historial de citas registrado. Desactivelo en su lugar.");
        }

        var hasSchedules = await _dbContext.Schedules
            .AnyAsync(sh => sh.StylistId == id);

        if (hasSchedules)
        {
            throw new DomainRuleException("No se puede eliminar el estilista porque tiene horarios asignados. Elimine sus horarios primero o desactivelo.");
        }

        try
        {
            _dbContext.Stylists.Remove(existing);
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            throw new DomainRuleException("No se puede eliminar el estilista porque tiene registros asociados. Desactivelo en su lugar.");
        }
    }

    private async Task EnsureStylistIsUniqueAsync(string normalizedName, int? excludeId = null)
    {
        var lower = normalizedName.ToLower();
        var exists = await _dbContext.Stylists.AnyAsync(s =>
            s.FullName.ToLower() == lower &&
            (!excludeId.HasValue || s.Id != excludeId.Value));

        if (exists)
        {
            throw new DomainRuleException("Ya existe un estilista registrado con ese nombre completo.");
        }
    }
}