using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public class ScheduleRules
{
    private static readonly Dictionary<string, string> AllowedDays = new(StringComparer.Ordinal)
    {
        ["lunes"] = "Lunes",
        ["martes"] = "Martes",
        ["miercoles"] = "Miercoles",
        ["jueves"] = "Jueves",
        ["viernes"] = "Viernes",
        ["sabado"] = "Sabado",
        ["domingo"] = "Domingo"
    };

    public string NormalizeDayOfWeek(string dayOfWeek)
    {
        if (string.IsNullOrWhiteSpace(dayOfWeek))
        {
            throw new DomainRuleException("El dia de la semana es obligatorio.");
        }

        var cleaned = Regex.Replace(dayOfWeek.Trim(), @"\s+", " ");
        var withoutAccents = RemoveAccents(cleaned).ToLowerInvariant();

        if (!AllowedDays.TryGetValue(withoutAccents, out var canonicalDay))
        {
            throw new DomainRuleException("El dia de la semana no es valido. Use Lunes, Martes, Miercoles, Jueves, Viernes, Sabado o Domingo.");
        }

        return canonicalDay;
    }

    public void ValidateTimeRange(TimeSpan startTime, TimeSpan endTime)
    {
        if (startTime >= endTime)
        {
            throw new DomainRuleException("La hora de inicio debe ser menor que la hora de fin.");
        }

        var duration = endTime - startTime;
        if (duration.TotalMinutes < 30)
        {
            throw new DomainRuleException("El bloque de horario debe tener al menos 30 minutos de duracion.");
        }
    }

    public bool HasOverlap(TimeSpan startA, TimeSpan endA, TimeSpan startB, TimeSpan endB)
    {
        return startA < endB && startB < endA;
    }

    private static string RemoveAccents(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(ch);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }
}