using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public class BillingRules
{
    public const decimal TaxRate = 0.15m;

    public decimal CalculateSubtotal(decimal unitPrice, int quantity)
    {
        try
        {
            ValidateUnitPrice(unitPrice);
            ValidateQuantity(quantity);
            return Math.Round(unitPrice * quantity, 2, MidpointRounding.AwayFromZero);
        }
        catch (DomainRuleException)
        {
            throw;
        }
    }

    public decimal CalculateTax(decimal subtotal)
    {
        try
        {
            if (subtotal < 0)
            {
                throw new DomainRuleException("El subtotal no puede ser negativo.");
            }

            return Math.Round(subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
        }
        catch (DomainRuleException)
        {
            throw;
        }
    }

    public decimal CalculateTotalWithTax(decimal subtotal)
    {
        try
        {
            var tax = CalculateTax(subtotal);
            return Math.Round(subtotal + tax, 2, MidpointRounding.AwayFromZero);
        }
        catch (DomainRuleException)
        {
            throw;
        }
    }

    public void ValidateUnitPrice(decimal price)
    {
        if (price <= 0)
        {
            throw new DomainRuleException("El precio del servicio debe ser mayor que cero.");
        }
    }

    public void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainRuleException("La cantidad debe ser al menos de uno.");
        }
    }
}