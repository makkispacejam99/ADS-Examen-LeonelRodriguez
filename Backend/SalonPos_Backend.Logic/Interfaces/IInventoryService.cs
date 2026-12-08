using SalonPos_Backend.Logic.Dtos;

namespace SalonPos_Backend.Logic.Interfaces;

public interface IInventoryService
{
    Task<List<SupplierResponseDto>> GetSuppliersAsync(bool? onlyActive = null);
    Task<SupplierResponseDto> CreateSupplierAsync(CreateSupplierRequestDto request);
    Task<List<ProductResponseDto>> GetProductsAsync(string? category = null, bool? onlyActive = null);
    Task<List<ProductResponseDto>> GetLowStockProductsAsync();
    Task<ProductResponseDto> CreateProductAsync(CreateProductRequestDto request);
    Task<ProductResponseDto> AdjustStockAsync(int productId, AdjustStockRequestDto request);
    Task<List<RestockResponseDto>> GetRestockRequestsAsync(string? status = null);
    Task<RestockResponseDto> CreateRestockRequestAsync(CreateRestockRequestDto request);
    Task<RestockResponseDto> ReceiveRestockRequestAsync(int restockId);
}