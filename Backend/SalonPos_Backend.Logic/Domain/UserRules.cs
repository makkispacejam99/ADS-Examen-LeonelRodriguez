using SalonPos_Backend.Logic.Exceptions;

namespace SalonPos_Backend.Logic.Domain;

public sealed class UserRules
{
    public const string RoleAdmin = "Administrador";
    public const string RoleManager = "Gerente";
    public const string RoleReception = "Recepcion";
    public const string RoleStylist = "Estilista";

    public const string RoleAdminOrManager = RoleAdmin + "," + RoleManager;
    public const string RoleFrontDesk = RoleAdmin + "," + RoleManager + "," + RoleReception;

    private const int MaxPhotoLength = 400_000;

    private static readonly Dictionary<string, string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        [RoleAdmin] = RoleAdmin,
        [RoleManager] = RoleManager,
        [RoleReception] = RoleReception,
        ["Recepcionista"] = RoleReception,
        ["Recepcionista/Cajero"] = RoleReception,
        [RoleStylist] = RoleStylist
    };

    public string NormalizeAndValidateRole(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            throw new DomainRuleException("Debe especificar un rol para el usuario.");
        }

        var trimmed = role.Trim();
        if (!AllowedRoles.TryGetValue(trimmed, out var canonicalRole))
        {
            throw new DomainRuleException("El rol especificado no es valido. Use Administrador, Gerente, Recepcion o Estilista.");
        }

        return canonicalRole;
    }

    public string NormalizeAndValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainRuleException("El correo electronico es obligatorio.");
        }

        var normalized = email.Trim().ToLowerInvariant();
        if (!normalized.Contains('@') || !normalized.Contains('.'))
        {
            throw new DomainRuleException("El formato del correo electronico no es valido.");
        }

        return normalized;
    }

    public string ValidateFullName(string? fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainRuleException("El nombre completo del usuario es obligatorio.");
        }

        var trimmed = fullName.Trim();
        if (trimmed.Length < 2 || trimmed.Length > 120)
        {
            throw new DomainRuleException("El nombre completo debe tener entre 2 y 120 caracteres.");
        }

        return trimmed;
    }

    public string? NormalizeAndValidatePhoto(string? photoUrl)
    {
        if (string.IsNullOrWhiteSpace(photoUrl))
        {
            return null;
        }

        var trimmed = photoUrl.Trim();
        if (!trimmed.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainRuleException("La foto de perfil no tiene un formato valido.");
        }

        if (trimmed.Length > MaxPhotoLength)
        {
            throw new DomainRuleException("La foto de perfil es demasiado grande. Use una imagen mas liviana.");
        }

        return trimmed;
    }

    public string ValidatePassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            throw new DomainRuleException("La contrasena debe tener al menos 8 caracteres.");
        }

        return password;
    }
}