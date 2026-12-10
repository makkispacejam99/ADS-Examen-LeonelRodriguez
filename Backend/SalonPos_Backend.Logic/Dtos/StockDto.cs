namespace SalonPos_Backend.Logic.Dtos;

public sealed class CreateSupplierRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class UpdateSupplierRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class SupplierResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ProductsCount { get; set; }
}

public sealed class CreateProductRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Insumo";
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SalePrice { get; set; }
    public bool IsActive { get; set; } = true;
    public int SupplierId { get; set; }
}

public sealed class UpdateProductRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Insumo";
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SalePrice { get; set; }
    public bool IsActive { get; set; } = true;
    public int SupplierId { get; set; }
}

public sealed class AdjustStockRequestDto
{
    public int DeltaQuantity { get; set; }
    public string? Notes { get; set; }
}

public sealed class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public bool IsLowStock { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SalePrice { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
}

public sealed class CreateRestockRequestDto
{
    public int ProductId { get; set; }
    public int? SupplierId { get; set; }
    public int Quantity { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public sealed class RestockResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; }
    public DateTime? ReceivedAt { get; set; }
    public int UpdatedProductStock { get; set; }
}