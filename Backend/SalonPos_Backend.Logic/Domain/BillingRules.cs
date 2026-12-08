using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public class BillingRules
{
    public const decimal StandardIsvRate = 0.15m;
    public const string CurrencyCode = "L.";

    public void ValidateUnitPrice(decimal unitPrice)
    {
        if (unitPrice <= 0m)
        {
            throw new DomainRuleException("El precio del servicio debe ser mayor que cero.");
        }
    }

    public decimal CalculateIsvAmount(decimal subtotal)
    {
        ValidateUnitPrice(subtotal);
        return Math.Round(subtotal * StandardIsvRate, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateTotalWithIsv(decimal subtotal)
    {
        var isv = CalculateIsvAmount(subtotal);
        return Math.Round(subtotal + isv, 2, MidpointRounding.AwayFromZero);
    }
}