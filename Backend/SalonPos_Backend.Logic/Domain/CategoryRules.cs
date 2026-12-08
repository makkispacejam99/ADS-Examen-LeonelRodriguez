using System.Text.RegularExpressions;
using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public class CategoryRules
{
    public string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainRuleException("El nombre de la categoria es obligatorio.");
        }

        var cleaned = Regex.Replace(name.Trim(), @"\s+", " ");
        if (cleaned.Length < 3)
        {
            throw new DomainRuleException("El nombre de la categoria debe tener al menos 3 caracteres.");
        }

        return cleaned;
    }

    public string NormalizeDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainRuleException("La descripcion de la categoria es obligatoria.");
        }

        var cleaned = Regex.Replace(description.Trim(), @"\s+", " ");
        if (cleaned.Length < 5)
        {
            throw new DomainRuleException("La descripcion de la categoria debe tener al menos 5 caracteres.");
        }

        return cleaned;
    }
}