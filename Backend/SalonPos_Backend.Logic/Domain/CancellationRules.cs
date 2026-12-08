using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public static class CancellationRules
{
    private static readonly HashSet<string> AllowedReasons = new(StringComparer.OrdinalIgnoreCase)
    {
        "Ausencia",
        "Reprogramacion",
        "Inconformidad",
        "Falla operativa",
        "Otro"
    };

    public static string NormalizeAndValidateReason(string? reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainRuleException("Debe seleccionar un motivo de cancelacion valido.");
        }

        var trimmed = reason.Trim();

        if (!AllowedReasons.Contains(trimmed))
        {
            throw new DomainRuleException("El motivo de cancelacion seleccionado no es valido.");
        }

        if (string.Equals(trimmed, "Reprogramacion", StringComparison.OrdinalIgnoreCase))
        {
            return "Reprogramacion";
        }

        if (string.Equals(trimmed, "Falla operativa", StringComparison.OrdinalIgnoreCase))
        {
            return "Falla operativa";
        }

        return char.ToUpperInvariant(trimmed[0]) + trimmed[1..].ToLowerInvariant();
    }

    public static void ValidateCancellation(
        string currentStatus,
        bool hasExistingSale,
        string? reason,
        string? notes)
    {
        if (string.Equals(currentStatus, "Completada", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainRuleException("No se puede cancelar una cita que ya fue completada.");
        }

        if (string.Equals(currentStatus, "Cancelada", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainRuleException("La cita ya se encuentra cancelada.");
        }

        if (hasExistingSale)
        {
            throw new DomainRuleException("No se puede cancelar directamente una cita que ya tiene un cobro registrado.");
        }

        var normalizedReason = NormalizeAndValidateReason(reason);
        var isInProgress = string.Equals(currentStatus, "En proceso", StringComparison.OrdinalIgnoreCase);
        var isOtherReason = string.Equals(normalizedReason, "Otro", StringComparison.OrdinalIgnoreCase);

        if ((isInProgress || isOtherReason) && string.IsNullOrWhiteSpace(notes))
        {
            throw new DomainRuleException("Debe ingresar una justificacion escrita cuando la cita esta 'En proceso' o el motivo es 'Otro'.");
        }
    }
}