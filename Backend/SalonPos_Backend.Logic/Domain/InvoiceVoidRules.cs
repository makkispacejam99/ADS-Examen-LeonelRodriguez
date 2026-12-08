using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public static class InvoiceVoidRules
{
    public const string StatusIssued = "Emitida";
    public const string StatusVoided = "Anulada";
    public const string OtherReason = "Otro";

    private static readonly Dictionary<string, string> AllowedReasons = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Error en monto o servicios"] = "Error en monto o servicios",
        ["Error en cliente o metodo de pago"] = "Error en cliente o metodo de pago",
        ["Cobro duplicado"] = "Cobro duplicado",
        ["Devolucion o ajuste"] = "Devolucion o ajuste",
        ["Otro"] = "Otro"
    };

    public static string NormalizeAndValidateReason(string? reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainRuleException("Debe seleccionar un motivo para anular la factura.");
        }

        var trimmed = reason.Trim();

        if (!AllowedReasons.TryGetValue(trimmed, out var canonicalReason))
        {
            throw new DomainRuleException("El motivo de anulacion seleccionado no es valido.");
        }

        return canonicalReason;
    }

    public static void ValidateVoid(
        string? currentStatus,
        string? reason,
        string? notes)
    {
        if (string.Equals(currentStatus, StatusVoided, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainRuleException("La factura ya se encuentra anulada.");
        }

        var canonicalReason = NormalizeAndValidateReason(reason);

        if (string.Equals(canonicalReason, OtherReason, StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrWhiteSpace(notes))
        {
            throw new DomainRuleException("Debe ingresar una justificacion escrita cuando selecciona el motivo 'Otro'.");
        }
    }
}
