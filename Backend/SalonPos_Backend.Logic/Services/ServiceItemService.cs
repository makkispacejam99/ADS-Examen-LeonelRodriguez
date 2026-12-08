using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class ServiceItemService : IServiceItemService
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;
    private readonly BillingRules _billingRules;

    public ServiceItemService(SalonPos_Backend.Data.DbContext dbContext, BillingRules billingRules)
    {
        _dbContext = dbContext;
        _billingRules = billingRules;
    }

    public async Task<IEnumerable<Service>> GetAllAsync(int? categoryId = null, string? search = null)
    {
        var query = _dbContext.Services
            .AsNoTracking()
            .Include(s => s.ServiceCategory)
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(s => s.ServiceCategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s =>
                s.Name.ToLower().Contains(term) ||
                s.Description.ToLower().Contains(term));
        }

        return await query.OrderBy(s => s.Name).ToListAsync();
    }

    public async Task<Service> GetByIdAsync(int id)
    {
        var service = await _dbContext.Services
            .AsNoTracking()
            .Include(s => s.ServiceCategory)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (service is null)
        {
            throw new EntityNotFoundException($"No se encontro el servicio con el id {id}.");
        }

        return service;
    }

    public async Task<Service> CreateAsync(Service service)
    {
        _billingRules.ValidateUnitPrice(service.Price);
        await EnsureCategoryExistsAsync(service.ServiceCategoryId);

        service.Name = service.Name.Trim();
        service.Description = service.Description.Trim();
        service.IsActive = true;

        _dbContext.Services.Add(service);
        await _dbContext.SaveChangesAsync();
        return service;
    }

    public async Task<Service> UpdateAsync(int id, Service service)
    {
        _billingRules.ValidateUnitPrice(service.Price);
        await EnsureCategoryExistsAsync(service.ServiceCategoryId);

        var existing = await _dbContext.Services.FirstOrDefaultAsync(s => s.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro el servicio con el id {id}.");
        }

        existing.Name = service.Name.Trim();
        existing.Description = service.Description.Trim();
        existing.Price = service.Price;
        existing.DurationMinutes = service.DurationMinutes;
        existing.ServiceCategoryId = service.ServiceCategoryId;
        existing.IsActive = service.IsActive;

        await _dbContext.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _dbContext.Services.FirstOrDefaultAsync(s => s.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro el servicio con el id {id}.");
        }

        _dbContext.Services.Remove(existing);
        await _dbContext.SaveChangesAsync();
    }

    private async Task EnsureCategoryExistsAsync(int categoryId)
    {
        var exists = await _dbContext.ServiceCategories.AnyAsync(sc => sc.Id == categoryId);

        if (!exists)
        {
            throw new EntityNotFoundException($"No se encontro la categoria de servicio con el id {categoryId}.");
        }
    }
}