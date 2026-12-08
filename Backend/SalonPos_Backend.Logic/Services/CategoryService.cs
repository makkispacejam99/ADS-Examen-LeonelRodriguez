using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class CategoryService : ICategory
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;
    private readonly CategoryRules _categoryRules;

    public CategoryService(SalonPos_Backend.Data.DbContext dbContext, CategoryRules categoryRules)
    {
        _dbContext = dbContext;
        _categoryRules = categoryRules;
    }

    public async Task<IEnumerable<Category>> GetAllAsync(string? search = null)
    {
        var query = _dbContext.ServiceCategories.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(sc =>
                sc.Name.ToLower().Contains(term) ||
                sc.Description.ToLower().Contains(term));
        }

        return await query.OrderBy(sc => sc.Name).ToListAsync();
    }

    public async Task<Category> GetByIdAsync(int id)
    {
        var category = await _dbContext.ServiceCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(sc => sc.Id == id);

        if (category is null)
        {
            throw new EntityNotFoundException($"No se encontro la categoria de servicio con el id {id}.");
        }

        return category;
    }

    public async Task<Category> CreateAsync(Category category)
    {
        var normalizedName = _categoryRules.NormalizeName(category.Name);
        var normalizedDescription = _categoryRules.NormalizeDescription(category.Description);

        await EnsureCategoryNameIsUniqueAsync(normalizedName);

        category.Name = normalizedName;
        category.Description = normalizedDescription;

        _dbContext.ServiceCategories.Add(category);
        await _dbContext.SaveChangesAsync();
        return category;
    }

    public async Task<Category> UpdateAsync(int id, Category category)
    {
        var normalizedName = _categoryRules.NormalizeName(category.Name);
        var normalizedDescription = _categoryRules.NormalizeDescription(category.Description);

        var existing = await _dbContext.ServiceCategories.FirstOrDefaultAsync(sc => sc.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro la categoria de servicio con el id {id}.");
        }

        await EnsureCategoryNameIsUniqueAsync(normalizedName, id);

        existing.Name = normalizedName;
        existing.Description = normalizedDescription;

        await _dbContext.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _dbContext.ServiceCategories.FirstOrDefaultAsync(sc => sc.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro la categoria de servicio con el id {id}.");
        }

        var hasServices = await _dbContext.Services.AnyAsync(s => s.ServiceCategoryId == id);
        if (hasServices)
        {
            throw new DomainRuleException("No se puede eliminar la categoria porque tiene servicios asociados.");
        }

        _dbContext.ServiceCategories.Remove(existing);
        await _dbContext.SaveChangesAsync();
    }

    private async Task EnsureCategoryNameIsUniqueAsync(string categoryName, int? excludeId = null)
    {
        var normalized = categoryName.ToLower();
        var exists = await _dbContext.ServiceCategories.AnyAsync(sc =>
            sc.Name.ToLower() == normalized &&
            (!excludeId.HasValue || sc.Id != excludeId.Value));

        if (exists)
        {
            throw new DomainRuleException("Ya existe una categoria de servicio registrada con ese nombre.");
        }
    }
}