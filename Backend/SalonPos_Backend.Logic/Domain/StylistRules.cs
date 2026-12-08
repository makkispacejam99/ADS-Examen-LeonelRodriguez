using System.Text.RegularExpressions;
using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public class StylistRules
{
    public string NormalizeName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainRuleException("El nombre del estilista es obligatorio.");
        }

        var cleaned = Regex.Replace(fullName.Trim(), @"\s+", " ");
        if (cleaned.Length < 3)
        {
            throw new DomainRuleException("El nombre del estilista debe tener al menos 3 caracteres.");
        }

        return cleaned;
    }

    public string NormalizeSpecialty(string specialty)
    {
        if (string.IsNullOrWhiteSpace(specialty))
        {
            throw new DomainRuleException("La especialidad del estilista es obligatoria.");
        }

        var cleaned = Regex.Replace(specialty.Trim(), @"\s+", " ");
        if (cleaned.Length < 3)
        {
            throw new DomainRuleException("La especialidad debe tener al menos 3 caracteres.");
        }

        return cleaned;
    }
}
