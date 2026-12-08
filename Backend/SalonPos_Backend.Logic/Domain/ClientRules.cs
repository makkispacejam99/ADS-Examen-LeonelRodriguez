using System.Text.RegularExpressions;
using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public class ClientRules
{
    private static readonly Regex HondurasPhoneRegex = new(@"^(\+504\s?)?[23789]\d{3}-?\d{4}$", RegexOptions.Compiled);

    public string NormalizeFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainRuleException("El nombre completo del cliente es obligatorio.");
        }

        var cleaned = Regex.Replace(fullName.Trim(), @"\s+", " ");
        if (cleaned.Length < 3)
        {
            throw new DomainRuleException("El nombre completo del cliente debe tener al menos 3 caracteres.");
        }

        return cleaned;
    }

    public string ValidateAndNormalizePhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new DomainRuleException("El numero de telefono del cliente es obligatorio.");
        }

        var trimmed = phone.Trim();
        if (!HondurasPhoneRegex.IsMatch(trimmed))
        {
            throw new DomainRuleException("El telefono debe tener un formato valido de Honduras (ej. +504 9988-7766 o 9988-7766).");
        }

        var digitsOnly = Regex.Replace(trimmed, @"\D", "");
        var localDigits = digitsOnly.StartsWith("504") ? digitsOnly[3..] : digitsOnly;
        return $"+504 {localDigits[..4]}-{localDigits[4..]}";
    }

    public string ValidateAndNormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainRuleException("El correo electronico del cliente es obligatorio.");
        }

        var normalized = email.Trim().ToLowerInvariant();
        if (!normalized.Contains('@') || !normalized.Contains('.'))
        {
            throw new DomainRuleException("El correo electronico ingresado no tiene un formato valido.");
        }

        return normalized;
    }
}