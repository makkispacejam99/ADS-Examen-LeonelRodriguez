using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;
using AppDbContext = SalonPos_Backend.Data.DbContext;

namespace SalonPos_Backend.Logic.Services;

public sealed class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly UserRules _userRules;

    public UserService(AppDbContext context, UserRules userRules)
    {
        _context = context;
        _userRules = userRules;
    }

    public async Task<List<UserSummaryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(u => u.Role)
            .OrderBy(u => u.Id)
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role != null ? u.Role.Name : string.Empty,
                PhotoUrl = u.PhotoUrl,
                IsActive = u.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<UserSummaryDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
        {
            throw new EntityNotFoundException($"No se encontro el usuario con ID {id}.");
        }

        return new UserSummaryDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role?.Name ?? string.Empty,
            PhotoUrl = user.PhotoUrl,
            IsActive = user.IsActive
        };
    }

    public async Task<UserSummaryDto> CreateAsync(CreateUserRequestDto request, CancellationToken cancellationToken = default)
    {
        var fullName = _userRules.ValidateFullName(request.FullName);
        var email = _userRules.NormalizeAndValidateEmail(request.Email);
        var password = _userRules.ValidatePassword(request.Password);
        var roleName = _userRules.NormalizeAndValidateRole(request.Role);
        var photoUrl = _userRules.NormalizeAndValidatePhoto(request.PhotoUrl);

        var exists = await _context.Users.AnyAsync(u => u.Email.ToLower() == email, cancellationToken);
        if (exists)
        {
            throw new DomainRuleException($"Ya existe un usuario registrado con el correo '{email}'.");
        }

        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == roleName, cancellationToken);
        if (role is null)
        {
            throw new DomainRuleException($"El rol '{roleName}' no existe en la base de datos.");
        }

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = AuthService.HashPassword(password),
            RoleId = role.Id,
            PhotoUrl = photoUrl,
            IsActive = request.IsActive
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return new UserSummaryDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = role.Name,
            PhotoUrl = user.PhotoUrl,
            IsActive = user.IsActive
        };
    }

    public async Task<UserSummaryDto> UpdateAsync(int id, UpdateUserRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
        {
            throw new EntityNotFoundException($"No se encontro el usuario con ID {id}.");
        }

        var fullName = _userRules.ValidateFullName(request.FullName);
        var email = _userRules.NormalizeAndValidateEmail(request.Email);
        var roleName = _userRules.NormalizeAndValidateRole(request.Role);
        var photoUrl = _userRules.NormalizeAndValidatePhoto(request.PhotoUrl);

        var duplicateEmail = await _context.Users
            .AnyAsync(u => u.Id != id && u.Email.ToLower() == email, cancellationToken);
        if (duplicateEmail)
        {
            throw new DomainRuleException($"Ya existe otro usuario registrado con el correo '{email}'.");
        }

        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == roleName, cancellationToken);
        if (role is null)
        {
            throw new DomainRuleException($"El rol '{roleName}' no existe en la base de datos.");
        }

        var currentRoleName = user.Role?.Name;
        var isLeavingProtectedRole = user.IsActive
            && IsProtectedRole(currentRoleName)
            && (!request.IsActive || !string.Equals(role.Name, currentRoleName, StringComparison.OrdinalIgnoreCase));

        if (isLeavingProtectedRole)
        {
            var remainingHolders = await _context.Users
                .Include(u => u.Role)
                .CountAsync(u => u.Id != id && u.IsActive && u.Role != null && u.Role.Name == currentRoleName, cancellationToken);

            if (remainingHolders == 0)
            {
                throw new DomainRuleException($"No se puede desactivar ni cambiar el rol del unico {currentRoleName!.ToLowerInvariant()} activo del sistema.");
            }
        }

        user.FullName = fullName;
        user.Email = email;
        user.RoleId = role.Id;
        user.PhotoUrl = photoUrl;
        user.IsActive = request.IsActive;

        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            var validNewPassword = _userRules.ValidatePassword(request.NewPassword);
            user.PasswordHash = AuthService.HashPassword(validNewPassword);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new UserSummaryDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = role.Name,
            PhotoUrl = user.PhotoUrl,
            IsActive = user.IsActive
        };
    }

    public async Task DeleteAsync(int id, DeleteUserRequestDto request, int currentUserId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
        {
            throw new EntityNotFoundException($"No se encontro el usuario con ID {id}.");
        }

        if (user.Id == currentUserId)
        {
            throw new DomainRuleException("No puede eliminar su propia cuenta mientras la sesion esta abierta.");
        }

        var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == currentUserId, cancellationToken);
        if (currentUser is null || !AuthService.VerifyPassword(request.Password ?? string.Empty, currentUser.PasswordHash))
        {
            throw new DomainRuleException("La contrasena del administrador no es correcta.");
        }

        var roleName = user.Role?.Name;
        if (user.IsActive && IsProtectedRole(roleName))
        {
            var remainingHolders = await _context.Users
                .Include(u => u.Role)
                .CountAsync(u => u.Id != id && u.IsActive && u.Role != null && u.Role.Name == roleName, cancellationToken);

            if (remainingHolders == 0)
            {
                throw new DomainRuleException($"No se puede eliminar el unico {roleName!.ToLowerInvariant()} activo del sistema.");
            }
        }

        var cancelledAppointments = await _context.Appointments
            .Where(a => a.CancelledByUserId == id)
            .ToListAsync(cancellationToken);

        foreach (var appointment in cancelledAppointments)
        {
            appointment.CancelledByUserId = null;
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static bool IsProtectedRole(string? roleName)
    {
        return string.Equals(roleName, UserRules.RoleAdmin, StringComparison.OrdinalIgnoreCase)
            || string.Equals(roleName, UserRules.RoleManager, StringComparison.OrdinalIgnoreCase);
    }
}