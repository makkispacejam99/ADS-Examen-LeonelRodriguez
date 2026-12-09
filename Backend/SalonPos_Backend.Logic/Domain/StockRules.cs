using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public static class InventoryRules
{
    public const string StatusPending = "Pendiente";
    public const string StatusReceived = "Recibida";

    private static readonly Dictionary<string, string> AllowedCategories = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Insumo"] = "Insumo",
        ["Venta"] = "Venta",
        ["Ambos"] = "Ambos"
    };

    public static string NormalizeAndValidateCategory(string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return "Insumo";
        }

        var trimmed = category.Trim();
        if (!AllowedCategories.TryGetValue(trimmed, out var canonical))
        {
            throw new DomainRuleException("La categoria del producto no es valida. Use 'Insumo', 'Venta' o 'Ambos'.");
        }

        return canonical;
    }

    public static void ValidateSupplierData(string? name, string? email)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainRuleException("El nombre del proveedor es obligatorio.");
        }

        if (!string.IsNullOrWhiteSpace(email) && !email.Contains('@'))
        {
            throw new DomainRuleException("El correo electronico del proveedor no tiene un formato valido.");
        }
    }

    public static void ValidateProductData(
        string? name,
        string? category,
        int currentStock,
        int minimumStock,
        decimal unitCost,
        decimal salePrice)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainRuleException("El nombre del producto es obligatorio.");
        }

        NormalizeAndValidateCategory(category);

        if (currentStock < 0)
        {
            throw new DomainRuleException("El stock actual no puede ser negativo.");
        }

        if (minimumStock < 0)
        {
            throw new DomainRuleException("El stock minimo no puede ser negativo.");
        }

        if (unitCost < 0)
        {
            throw new DomainRuleException("El costo unitario no puede ser negativo.");
        }

        if (salePrice < 0)
        {
            throw new DomainRuleException("El precio de venta no puede ser negativo.");
        }
    }

    public static bool IsLowStock(int currentStock, int minimumStock, bool isActive)
    {
        return isActive && currentStock <= minimumStock;
    }

    public static void ValidateRestockQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainRuleException("La cantidad a reabastecer debe ser mayor que cero.");
        }
    }

    public static void ValidateReceiveRestock(string? currentStatus)
    {
        if (string.Equals(currentStatus, StatusReceived, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainRuleException("Esta solicitud de reabastecimiento ya fue recibida.");
        }
    }
}