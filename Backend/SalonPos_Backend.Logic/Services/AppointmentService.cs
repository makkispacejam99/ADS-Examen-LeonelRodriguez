using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.DTOs;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class AppointmentService : IAppointmentService
{
    private static readonly string[] AllowedStatuses =
    [
        "Programada",
        "Confirmada",
        "En proceso",
        "Completada",
        "Cancelada"
    ];

    private readonly SalonPos_Backend.Data.DbContext _dbContext;
    private readonly AppointmentRules _appointmentRules;
    private readonly ScheduleRules _scheduleRules;

    public AppointmentService(
        SalonPos_Backend.Data.DbContext dbContext,
        AppointmentRules appointmentRules,
        ScheduleRules scheduleRules)
    {
        _dbContext = dbContext;
        _appointmentRules = appointmentRules;
        _scheduleRules = scheduleRules;
    }

    public async Task<IEnumerable<Appointment>> GetAllAsync(DateTime? date = null, int? stylistId = null, int? clientId = null)
    {
        var query = _dbContext.Appointments
            .AsNoTracking()
            .Include(a => a.Client)
            .Include(a => a.Stylist)
            .Include(a => a.Details)
                .ThenInclude(d => d.Service)
            .AsQueryable();

        if (date.HasValue)
        {
            var targetDate = date.Value.Date;
            query = query.Where(a => a.AppointmentDate.Date == targetDate);
        }

        if (stylistId.HasValue && stylistId.Value > 0)
        {
            query = query.Where(a => a.StylistId == stylistId.Value);
        }

        if (clientId.HasValue && clientId.Value > 0)
        {
            query = query.Where(a => a.ClientId == clientId.Value);
        }

        return await query
            .OrderBy(a => a.AppointmentDate)
            .ToListAsync();
    }

    public async Task<Appointment> GetByIdAsync(int id)
    {
        var appointment = await _dbContext.Appointments
            .AsNoTracking()
            .Include(a => a.Client)
            .Include(a => a.Stylist)
            .Include(a => a.Details)
                .ThenInclude(d => d.Service)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            throw new EntityNotFoundException($"No se encontro la cita con el id {id}.");
        }

        return appointment;
    }

    public async Task<Appointment> CreateAsync(CreateAppointmentDto dto)
    {
        _appointmentRules.ValidateAppointmentDate(dto.AppointmentDate, DateTime.Now);

        var client = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == dto.ClientId);
        if (client is null)
        {
            throw new EntityNotFoundException($"No se encontro el cliente con el id {dto.ClientId}.");
        }

        if (!client.IsActive)
        {
            throw new DomainRuleException("No se puede agendar una cita para un cliente inactivo.");
        }

        var stylist = await _dbContext.Stylists.FirstOrDefaultAsync(s => s.Id == dto.StylistId);
        if (stylist is null)
        {
            throw new EntityNotFoundException($"No se encontro el estilista con el id {dto.StylistId}.");
        }

        if (!stylist.IsActive)
        {
            throw new DomainRuleException("No se puede agendar una cita con un estilista inactivo.");
        }

        if (dto.Services.Count == 0)
        {
            throw new DomainRuleException("Debe seleccionar al menos un servicio para la cita.");
        }

        foreach (var item in dto.Services)
        {
            if (item.Quantity <= 0)
            {
                throw new DomainRuleException("La cantidad de cada servicio en la cita debe ser mayor a cero.");
            }
        }

        var serviceIds = dto.Services.Select(s => s.ServiceId).Distinct().ToList();
        var services = await _dbContext.Services
            .Where(s => serviceIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id);

        int totalDurationMinutes = 0;
        decimal baseSubtotal = 0m;
        var details = new List<AppointmentDetail>();

        foreach (var item in dto.Services)
        {
            if (!services.TryGetValue(item.ServiceId, out var service))
            {
                throw new EntityNotFoundException($"No se encontro el servicio con el id {item.ServiceId}.");
            }

            if (!service.IsActive)
            {
                throw new DomainRuleException($"El servicio '{service.Name}' no esta disponible actualmente.");
            }

            _appointmentRules.ValidateDurationMinutes(service.DurationMinutes);

            var lineSubtotal = Math.Round(service.Price * item.Quantity, 2);
            totalDurationMinutes += service.DurationMinutes * item.Quantity;
            baseSubtotal += lineSubtotal;

            details.Add(new AppointmentDetail
            {
                ServiceId = service.Id,
                Quantity = item.Quantity,
                UnitPrice = service.Price,
                Subtotal = lineSubtotal
            });
        }

        _appointmentRules.ValidateDurationMinutes(totalDurationMinutes);

        var startTime = dto.AppointmentDate.TimeOfDay;
        var endTime = startTime.Add(TimeSpan.FromMinutes(totalDurationMinutes));

        await EnsureStylistHasScheduleAsync(dto.StylistId, dto.AppointmentDate, startTime, endTime);
        await EnsureNoConflictingAppointmentAsync(dto.StylistId, dto.AppointmentDate, startTime, endTime);

        var totalWithTax = Math.Round(
            baseSubtotal * (1m + SalonPos_Backend.Data.DbContext.StandardTaxRate),
            2);

        var appointment = new Appointment
        {
            AppointmentDate = dto.AppointmentDate,
            Status = "Programada",
            TotalAmount = totalWithTax,
            Notes = string.IsNullOrWhiteSpace(dto.Notes) ? string.Empty : dto.Notes.Trim(),
            ClientId = dto.ClientId,
            StylistId = dto.StylistId,
            Details = details
        };

        _dbContext.Appointments.Add(appointment);
        await _dbContext.SaveChangesAsync();

        return await GetByIdAsync(appointment.Id);
    }

    public async Task<Appointment> UpdateStatusAsync(int id, string status)
    {
        var normalizedStatus = NormalizeStatus(status);

        if (string.Equals(normalizedStatus, "Cancelada", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainRuleException("Para cancelar una cita debe registrar el motivo y la justificacion.");
        }

        var existing = await _dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro la cita con el id {id}.");
        }

        existing.Status = normalizedStatus;
        await _dbContext.SaveChangesAsync();

        return await GetByIdAsync(existing.Id);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _dbContext.Appointments
            .Include(a => a.Details)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro la cita con el id {id}.");
        }

        if (!string.Equals(existing.Status, "Cancelada", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainRuleException($"No se puede eliminar la cita porque su estado actual es '{existing.Status}'. Primero debe marcarla como 'Cancelada'.");
        }

        if (existing.Details.Count > 0)
        {
            _dbContext.AppointmentDetails.RemoveRange(existing.Details);
        }

        _dbContext.Appointments.Remove(existing);
        await _dbContext.SaveChangesAsync();
    }

    private async Task EnsureStylistHasScheduleAsync(
        int stylistId,
        DateTime appointmentDate,
        TimeSpan startTime,
        TimeSpan endTime)
    {
        var canonicalDay = _appointmentRules.GetCanonicalDayName(appointmentDate);
        var schedules = await _dbContext.Schedules
            .AsNoTracking()
            .Where(sh => sh.StylistId == stylistId && sh.IsAvailable)
            .ToListAsync();

        var matchingDaySchedules = schedules
            .Where(sh => TryNormalizeDay(sh.DayOfWeek) == canonicalDay)
            .ToList();

        if (matchingDaySchedules.Count == 0)
        {
            throw new DomainRuleException($"El estilista no tiene horario disponible los dias {canonicalDay}.");
        }

        var fitsWithinSchedule = matchingDaySchedules.Any(sh =>
            startTime >= sh.StartTime && endTime <= sh.EndTime);

        if (!fitsWithinSchedule)
        {
            throw new DomainRuleException($"La hora de la cita esta fuera del horario laboral del estilista para el dia {canonicalDay}.");
        }
    }

    private async Task EnsureNoConflictingAppointmentAsync(
        int stylistId,
        DateTime appointmentDate,
        TimeSpan startTime,
        TimeSpan endTime)
    {
        var targetDate = appointmentDate.Date;
        var sameDayAppointments = await _dbContext.Appointments
            .AsNoTracking()
            .Include(a => a.Details)
                .ThenInclude(d => d.Service)
            .Where(a =>
                a.StylistId == stylistId &&
                a.AppointmentDate.Date == targetDate &&
                a.Status != "Cancelada")
            .ToListAsync();

        foreach (var existing in sameDayAppointments)
        {
            var existingStart = existing.AppointmentDate.TimeOfDay;
            var existingMinutes = existing.Details.Sum(d =>
                (d.Service?.DurationMinutes ?? AppointmentRules.SlotIncrementMinutes) * Math.Max(1, d.Quantity));
            var existingEnd = existingStart.Add(TimeSpan.FromMinutes(Math.Max(AppointmentRules.SlotIncrementMinutes, existingMinutes)));

            if (_appointmentRules.HasOverlap(startTime, endTime, existingStart, existingEnd))
            {
                throw new DomainRuleException("El horario de la cita choca con otro espacio ya ocupado por el estilista.");
            }
        }
    }

    private string TryNormalizeDay(string dayOfWeek)
    {
        try
        {
            return _scheduleRules.NormalizeDayOfWeek(dayOfWeek);
        }
        catch (DomainRuleException)
        {
            return dayOfWeek.Trim();
        }
    }

    private static string NormalizeStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            throw new DomainRuleException("El estado de la cita es obligatorio.");
        }

        var trimmed = status.Trim();
        var match = AllowedStatuses.FirstOrDefault(s =>
            string.Equals(s, trimmed, StringComparison.OrdinalIgnoreCase));

        if (match is null)
        {
            throw new DomainRuleException("Estado de cita no valido. Use Programada, Confirmada, En proceso, Completada o Cancelada.");
        }

        return match;
    }
}