using System.Text.RegularExpressions;
using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public class ServiceRules
{
    public string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainRuleException("El nombre del servicio es obligatorio.");
        }

        var cleaned = Regex.Replace(name.Trim(), @"\s+", " ");
        if (cleaned.Length < 3)
        {
            throw new DomainRuleException("El nombre del servicio debe tener al menos 3 caracteres.");
        }

        return cleaned;
    }

    public string NormalizeDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainRuleException("La descripcion del servicio es obligatoria.");
        }

        var cleaned = Regex.Replace(description.Trim(), @"\s+", " ");
        if (cleaned.Length < 5)
        {
            throw new DomainRuleException("La descripcion del servicio debe tener al menos 5 caracteres.");
        }

        return cleaned;
    }

    public void ValidateDuration(int durationMinutes)
    {
        if (durationMinutes < 10 || durationMinutes > 480)
        {
            throw new DomainRuleException("La duracion del servicio debe estar entre 10 y 480 minutos.");
        }

        if (durationMinutes % 5 != 0)
        {
            throw new DomainRuleException("La duracion del servicio debe expresarse en multiplos de 5 minutos.");
        }
    }
}