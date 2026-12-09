using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class ItemService : IServiceItem
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;
    private readonly BillingRules _billingRules;
    private readonly ServiceRules _serviceRules;

    public ItemService(
        SalonPos_Backend.Data.DbContext dbContext,
        BillingRules billingRules,
        ServiceRules serviceRules)
    {
        _dbContext = dbContext;
        _billingRules = billingRules;
        _serviceRules = serviceRules;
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
        ValidateServicePrice(service.Price);
        _serviceRules.ValidateDuration(service.DurationMinutes);

        var normalizedName = _serviceRules.NormalizeName(service.Name);
        var normalizedDescription = _serviceRules.NormalizeDescription(service.Description);

        await EnsureCategoryExistsAndIsActiveAsync(service.ServiceCategoryId);
        await EnsureServiceNameIsUniqueAsync(normalizedName);

        service.Name = normalizedName;
        service.Description = normalizedDescription;
        service.IsActive = true;

        _dbContext.Services.Add(service);
        await _dbContext.SaveChangesAsync();
        return service;
    }

    public async Task<Service> UpdateAsync(int id, Service service)
    {
        ValidateServicePrice(service.Price);
        _serviceRules.ValidateDuration(service.DurationMinutes);

        var normalizedName = _serviceRules.NormalizeName(service.Name);
        var normalizedDescription = _serviceRules.NormalizeDescription(service.Description);

        await EnsureCategoryExistsAndIsActiveAsync(service.ServiceCategoryId);

        var existing = await _dbContext.Services.FirstOrDefaultAsync(s => s.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro el servicio con el id {id}.");
        }

        await EnsureServiceNameIsUniqueAsync(normalizedName, id);

        existing.Name = normalizedName;
        existing.Description = normalizedDescription;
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

        var isUsedInDetails = await _dbContext.AppointmentDetails.AnyAsync(ad => ad.ServiceId == id);
        var isUsedInSales = await _dbContext.SaleDetails.AnyAsync(sd => sd.ServiceId == id);
        if (isUsedInDetails || isUsedInSales)
        {
            throw new DomainRuleException("No se puede eliminar el servicio porque ya forma parte de citas o facturas registradas. Desactivelo en su lugar.");
        }

        _dbContext.Services.Remove(existing);
        await _dbContext.SaveChangesAsync();
    }

    private void ValidateServicePrice(decimal price)
    {
        _billingRules.ValidateUnitPrice(price);
        if (price <= 0m)
        {
            throw new DomainRuleException("El precio del servicio debe ser mayor a cero.");
        }
    }

    private async Task EnsureCategoryExistsAndIsActiveAsync(int categoryId)
    {
        var exists = await _dbContext.ServiceCategories
            .AsNoTracking()
            .AnyAsync(sc => sc.Id == categoryId);

        if (!exists)
        {
            throw new EntityNotFoundException($"No se encontro la categoria de servicio con el id {categoryId}.");
        }
    }

    private async Task EnsureServiceNameIsUniqueAsync(string serviceName, int? excludeId = null)
    {
        var normalizedName = serviceName.ToLower();
        var exists = await _dbContext.Services.AnyAsync(s =>
            s.Name.ToLower() == normalizedName &&
            (!excludeId.HasValue || s.Id != excludeId.Value));

        if (exists)
        {
            throw new DomainRuleException("Ya existe un servicio registrado con ese nombre.");
        }
    }
}