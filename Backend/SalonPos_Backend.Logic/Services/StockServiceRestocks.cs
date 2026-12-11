using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;
public partial class StockService
{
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

