using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class StockService : IStockService
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;

    public StockService(SalonPos_Backend.Data.DbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<SupplierResponseDto>> GetSuppliersAsync(bool? onlyActive = null)
    {
        var query = _dbContext.Suppliers
            .AsNoTracking()
            .Include(s => s.Products)
            .AsQueryable();

        if (onlyActive.HasValue)
        {
            query = query.Where(s => s.IsActive == onlyActive.Value);
        }

        return await query
            .OrderBy(s => s.Name)
            .Select(s => new SupplierResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                ContactName = s.ContactName,
                Phone = s.Phone,
                Email = s.Email,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt,
                ProductsCount = s.Products.Count
            })
            .ToListAsync();
    }

    public async Task<SupplierResponseDto> CreateSupplierAsync(CreateSupplierRequestDto request)
    {
        InventoryRules.ValidateSupplierData(request.Name, request.Email);

        var normalizedName = request.Name.Trim();
        var exists = await _dbContext.Suppliers
            .AnyAsync(s => s.Name.ToLower() == normalizedName.ToLower());

        if (exists)
        {
            throw new DomainRuleException($"Ya existe un proveedor registrado con el nombre '{normalizedName}'.");
        }

        var supplier = new Supplier
        {
            Name = normalizedName,
            ContactName = string.IsNullOrWhiteSpace(request.ContactName) ? null : request.ContactName.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            IsActive = request.IsActive,
            CreatedAt = DateTime.Now
        };

        _dbContext.Suppliers.Add(supplier);
        await _dbContext.SaveChangesAsync();

        return new SupplierResponseDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            ContactName = supplier.ContactName,
            Phone = supplier.Phone,
            Email = supplier.Email,
            IsActive = supplier.IsActive,
            CreatedAt = supplier.CreatedAt,
            ProductsCount = 0
        };
    }

    public async Task<SupplierResponseDto> UpdateSupplierAsync(int supplierId, UpdateSupplierRequestDto request)
    {
        InventoryRules.ValidateSupplierData(request.Name, request.Email);

        var supplier = await _dbContext.Suppliers
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == supplierId);

        if (supplier is null)
        {
            throw new EntityNotFoundException($"No se encontro el proveedor con el id {supplierId}.");
        }

        var normalizedName = request.Name.Trim();
        var duplicate = await _dbContext.Suppliers
            .AnyAsync(s => s.Id != supplierId && s.Name.ToLower() == normalizedName.ToLower());

        if (duplicate)
        {
            throw new DomainRuleException($"Ya existe un proveedor registrado con el nombre '{normalizedName}'.");
        }

        supplier.Name = normalizedName;
        supplier.ContactName = string.IsNullOrWhiteSpace(request.ContactName) ? null : request.ContactName.Trim();
        supplier.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        supplier.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        supplier.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync();

        return new SupplierResponseDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            ContactName = supplier.ContactName,
            Phone = supplier.Phone,
            Email = supplier.Email,
            IsActive = supplier.IsActive,
            CreatedAt = supplier.CreatedAt,
            ProductsCount = supplier.Products.Count
        };
    }

    public async Task<List<ProductResponseDto>> GetProductsAsync(string? category = null, bool? onlyActive = null)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .Include(p => p.Supplier)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalizedCategory = InventoryRules.NormalizeAndValidateCategory(category);
            query = query.Where(p => p.Category == normalizedCategory);
        }

        if (onlyActive.HasValue)
        {
            query = query.Where(p => p.IsActive == onlyActive.Value);
        }

        var products = await query.OrderBy(p => p.Name).ToListAsync();
        return products.Select(MapToProductResponse).ToList();
    }

    public async Task<List<ProductResponseDto>> GetLowStockProductsAsync()
    {
        var products = await _dbContext.Products
            .AsNoTracking()
            .Include(p => p.Supplier)
            .Where(p => p.IsActive && p.CurrentStock <= p.MinimumStock)
            .OrderBy(p => p.CurrentStock)
            .ThenBy(p => p.Name)
            .ToListAsync();

        return products.Select(MapToProductResponse).ToList();
    }

    public async Task<ProductResponseDto> CreateProductAsync(CreateProductRequestDto request)
    {
        InventoryRules.ValidateProductData(
            request.Name,
            request.Category,
            request.CurrentStock,
            request.MinimumStock,
            request.UnitCost,
            request.SalePrice);

        var supplier = await _dbContext.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.SupplierId);

        if (supplier is null)
        {
            throw new EntityNotFoundException($"No se encontro el proveedor con el id {request.SupplierId}.");
        }

        if (!supplier.IsActive)
        {
            throw new DomainRuleException("No se puede asignar un producto a un proveedor inactivo.");
        }

        var normalizedName = request.Name.Trim();
        var duplicate = await _dbContext.Products
            .AnyAsync(p => p.Name.ToLower() == normalizedName.ToLower());

        if (duplicate)
        {
            throw new DomainRuleException($"Ya existe un producto registrado con el nombre '{normalizedName}'.");
        }

        var product = new Product
        {
            Name = normalizedName,
            Category = InventoryRules.NormalizeAndValidateCategory(request.Category),
            CurrentStock = request.CurrentStock,
            MinimumStock = request.MinimumStock,
            UnitCost = Math.Round(request.UnitCost, 2, MidpointRounding.AwayFromZero),
            SalePrice = Math.Round(request.SalePrice, 2, MidpointRounding.AwayFromZero),
            IsActive = request.IsActive,
            CreatedAt = DateTime.Now,
            UpdatedAt = null,
            SupplierId = supplier.Id
        };

        product.Supplier = supplier;

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();

        return MapToProductResponse(product);
    }

    public async Task<ProductResponseDto> UpdateProductAsync(int productId, UpdateProductRequestDto request)
    {
        InventoryRules.ValidateProductData(
            request.Name,
            request.Category,
            request.CurrentStock,
            request.MinimumStock,
            request.UnitCost,
            request.SalePrice);

        var product = await _dbContext.Products
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product is null)
        {
            throw new EntityNotFoundException($"No se encontro el producto con el id {productId}.");
        }

        var supplier = await _dbContext.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.SupplierId);

        if (supplier is null)
        {
            throw new EntityNotFoundException($"No se encontro el proveedor con el id {request.SupplierId}.");
        }

        if (!supplier.IsActive)
        {
            throw new DomainRuleException("No se puede asignar un producto a un proveedor inactivo.");
        }

        var normalizedName = request.Name.Trim();
        var duplicate = await _dbContext.Products
            .AnyAsync(p => p.Id != productId && p.Name.ToLower() == normalizedName.ToLower());

        if (duplicate)
        {
            throw new DomainRuleException($"Ya existe un producto registrado con el nombre '{normalizedName}'.");
        }

        product.Name = normalizedName;
        product.Category = InventoryRules.NormalizeAndValidateCategory(request.Category);
        product.CurrentStock = request.CurrentStock;
        product.MinimumStock = request.MinimumStock;
        product.UnitCost = Math.Round(request.UnitCost, 2, MidpointRounding.AwayFromZero);
        product.SalePrice = Math.Round(request.SalePrice, 2, MidpointRounding.AwayFromZero);
        product.IsActive = request.IsActive;
        product.SupplierId = supplier.Id;
        product.Supplier = supplier;
        product.UpdatedAt = DateTime.Now;

        await _dbContext.SaveChangesAsync();

        return MapToProductResponse(product);
    }

    public async Task<ProductResponseDto> AdjustStockAsync(int productId, AdjustStockRequestDto request)
    {
        if (request.DeltaQuantity == 0)
        {
            throw new DomainRuleException("El ajuste de stock no puede ser cero.");
        }

        var product = await _dbContext.Products
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product is null)
        {
            throw new EntityNotFoundException($"No se encontro el producto con el id {productId}.");
        }

        var newStock = product.CurrentStock + request.DeltaQuantity;
        if (newStock < 0)
        {
            throw new DomainRuleException("El ajuste dejaria el stock actual en negativo.");
        }

        product.CurrentStock = newStock;
        product.UpdatedAt = DateTime.Now;

        await _dbContext.SaveChangesAsync();

        return MapToProductResponse(product);
    }

    public async Task<List<RestockResponseDto>> GetRestockRequestsAsync(string? status = null)
    {
        var query = _dbContext.RestockRequests
            .AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.Supplier)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var trimmedStatus = status.Trim();
            query = query.Where(r => r.Status == trimmedStatus);
        }

        return await query
            .OrderByDescending(r => r.RequestedAt)
            .Select(r => new RestockResponseDto
            {
                Id = r.Id,
                ProductId = r.ProductId,
                ProductName = r.Product != null ? r.Product.Name : string.Empty,
                SupplierId = r.SupplierId,
                SupplierName = r.Supplier != null ? r.Supplier.Name : string.Empty,
                Quantity = r.Quantity,
                Status = r.Status,
                Notes = r.Notes,
                RequestedAt = r.RequestedAt,
                ReceivedAt = r.ReceivedAt,
                UpdatedProductStock = r.Product != null ? r.Product.CurrentStock : 0
            })
            .ToListAsync();
    }

    public async Task<RestockResponseDto> CreateRestockRequestAsync(CreateRestockRequestDto request)
    {
        InventoryRules.ValidateRestockQuantity(request.Quantity);

        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId);

        if (product is null)
        {
            throw new EntityNotFoundException($"No se encontro el producto con el id {request.ProductId}.");
        }

        var targetSupplierId = request.SupplierId ?? product.SupplierId;
        var supplier = await _dbContext.Suppliers
            .FirstOrDefaultAsync(s => s.Id == targetSupplierId);

        if (supplier is null)
        {
            throw new EntityNotFoundException($"No se encontro el proveedor con el id {targetSupplierId}.");
        }

        if (!supplier.IsActive)
        {
            throw new DomainRuleException("No se puede solicitar reabastecimiento a un proveedor inactivo.");
        }

        var restock = new RestockRequest
        {
            ProductId = product.Id,
            SupplierId = supplier.Id,
            Quantity = request.Quantity,
            Status = InventoryRules.StatusPending,
            Notes = request.Notes?.Trim() ?? string.Empty,
            RequestedAt = DateTime.Now,
            ReceivedAt = null
        };

        _dbContext.RestockRequests.Add(restock);
        await _dbContext.SaveChangesAsync();

        return new RestockResponseDto
        {
            Id = restock.Id,
            ProductId = product.Id,
            ProductName = product.Name,
            SupplierId = supplier.Id,
            SupplierName = supplier.Name,
            Quantity = restock.Quantity,
            Status = restock.Status,
            Notes = restock.Notes,
            RequestedAt = restock.RequestedAt,
            ReceivedAt = restock.ReceivedAt,
            UpdatedProductStock = product.CurrentStock
        };
    }

    public async Task<RestockResponseDto> ReceiveRestockRequestAsync(int restockId)
    {
        var restock = await _dbContext.RestockRequests
            .Include(r => r.Product)
            .Include(r => r.Supplier)
            .FirstOrDefaultAsync(r => r.Id == restockId);

        if (restock is null)
        {
            throw new EntityNotFoundException($"No se encontro la solicitud de reabastecimiento con el id {restockId}.");
        }

        InventoryRules.ValidateReceiveRestock(restock.Status);

        restock.Status = InventoryRules.StatusReceived;
        restock.ReceivedAt = DateTime.Now;
        restock.Product.CurrentStock += restock.Quantity;
        restock.Product.UpdatedAt = DateTime.Now;

        await _dbContext.SaveChangesAsync();

        return new RestockResponseDto
        {
            Id = restock.Id,
            ProductId = restock.ProductId,
            ProductName = restock.Product.Name,
            SupplierId = restock.SupplierId,
            SupplierName = restock.Supplier.Name,
            Quantity = restock.Quantity,
            Status = restock.Status,
            Notes = restock.Notes,
            RequestedAt = restock.RequestedAt,
            ReceivedAt = restock.ReceivedAt,
            UpdatedProductStock = restock.Product.CurrentStock
        };
    }

    private static ProductResponseDto MapToProductResponse(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Category = product.Category,
            CurrentStock = product.CurrentStock,
            MinimumStock = product.MinimumStock,
            IsLowStock = InventoryRules.IsLowStock(product.CurrentStock, product.MinimumStock, product.IsActive),
            UnitCost = product.UnitCost,
            SalePrice = product.SalePrice,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt,
            SupplierId = product.SupplierId,
            SupplierName = product.Supplier?.Name ?? string.Empty
        };
    }
}