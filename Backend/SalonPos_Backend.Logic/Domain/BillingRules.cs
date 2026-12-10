using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public sealed record BillingTotals(
    decimal SubtotalAmount,
    decimal TaxAmount,
    decimal TotalAmount,
    decimal ChangeAmount);

public class BillingRules
{
    public const string CurrencyCode = "HNL";
    private const decimal TaxRate = 0.15m;

    public static IReadOnlyList<string> PaymentMethods { get; } = new[]
    {
        "Efectivo",
        "Tarjeta",
        "Transferencia"
    };

    private static readonly HashSet<string> AllowedPaymentMethods = new(PaymentMethods, StringComparer.OrdinalIgnoreCase);

    public void ValidateUnitPrice(decimal unitPrice)
    {
        if (unitPrice < 0m)
        {
            throw new DomainRuleException("El precio unitario no puede ser negativo.");
        }
    }

    public decimal CalculateIsvAmount(decimal amount)
    {
        ValidateUnitPrice(amount);
        return Math.Round(amount * TaxRate, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateTotalWithIsv(decimal amount)
    {
        var subtotal = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        var tax = CalculateIsvAmount(subtotal);
        return Math.Round(subtotal + tax, 2, MidpointRounding.AwayFromZero);
    }

    public string NormalizePaymentMethod(string? method)
    {
        if (string.IsNullOrWhiteSpace(method))
        {
            throw new DomainRuleException("Debe indicar un metodo de pago.");
        }

        var trimmed = method.Trim();

        if (!AllowedPaymentMethods.Contains(trimmed))
        {
            throw new DomainRuleException("Metodo de pago no valido. Use Efectivo, Tarjeta o Transferencia.");
        }

        return char.ToUpperInvariant(trimmed[0]) + trimmed[1..].ToLowerInvariant();
    }

    public BillingTotals CalculateTotals(
        IEnumerable<(decimal UnitPrice, int Quantity)> items,
        string? paymentMethod,
        decimal amountReceived,
        string? paymentReference)
    {
        var itemList = items.ToList();

        if (itemList.Count == 0)
        {
            throw new DomainRuleException("Debe incluir al menos un servicio o concepto para realizar el cobro.");
        }

        decimal rawSubtotal = 0m;

        foreach (var item in itemList)
        {
            ValidateUnitPrice(item.UnitPrice);

            if (item.Quantity <= 0)
            {
                throw new DomainRuleException("La cantidad de cada concepto debe ser mayor que cero.");
            }

            rawSubtotal += item.UnitPrice * item.Quantity;
        }

        var normalizedMethod = NormalizePaymentMethod(paymentMethod);
        var subtotal = Math.Round(rawSubtotal, 2, MidpointRounding.AwayFromZero);
        var tax = CalculateIsvAmount(subtotal);
        var total = Math.Round(subtotal + tax, 2, MidpointRounding.AwayFromZero);

        decimal change = 0m;

        if (string.Equals(normalizedMethod, "Efectivo", StringComparison.OrdinalIgnoreCase))
        {
            var roundedReceived = Math.Round(amountReceived, 2, MidpointRounding.AwayFromZero);

            if (roundedReceived < total)
            {
                throw new DomainRuleException($"El monto recibido (L. {roundedReceived:F2}) no puede ser menor al total a pagar (L. {total:F2}).");
            }

            change = Math.Round(roundedReceived - total, 2, MidpointRounding.AwayFromZero);
        }
        else if (string.IsNullOrWhiteSpace(paymentReference))
        {
            throw new DomainRuleException($"Debe ingresar una referencia o comprobante para pagos con {normalizedMethod}.");
        }

        return new BillingTotals(subtotal, tax, total, change);
    }
}