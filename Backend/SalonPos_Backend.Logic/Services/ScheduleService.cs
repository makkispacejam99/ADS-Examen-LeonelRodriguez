using Microsoft.EntityFrameworkCore;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Logic.Services;

public class ScheduleService : IScheduleService
{
    private readonly SalonPos_Backend.Data.DbContext _dbContext;
    private readonly ScheduleRules _scheduleRules;

    public ScheduleService(SalonPos_Backend.Data.DbContext dbContext, ScheduleRules scheduleRules)
    {
        _dbContext = dbContext;
        _scheduleRules = scheduleRules;
    }

    public async Task<IEnumerable<Schedule>> GetAllAsync(int? stylistId = null)
    {
        var query = _dbContext.Schedules
            .AsNoTracking()
            .Include(sh => sh.Stylist)
            .AsQueryable();

        if (stylistId.HasValue && stylistId.Value > 0)
        {
            query = query.Where(sh => sh.StylistId == stylistId.Value);
        }

        return await query
            .OrderBy(sh => sh.StylistId)
            .ThenBy(sh => sh.DayOfWeek)
            .ThenBy(sh => sh.StartTime)
            .ToListAsync();
    }

    public async Task<Schedule> GetByIdAsync(int id)
    {
        var schedule = await _dbContext.Schedules
            .AsNoTracking()
            .Include(sh => sh.Stylist)
            .FirstOrDefaultAsync(sh => sh.Id == id);

        if (schedule is null)
        {
            throw new EntityNotFoundException($"No se encontro el horario con el id {id}.");
        }

        return schedule;
    }

    public async Task<Schedule> CreateAsync(Schedule schedule)
    {
        var normalizedDay = _scheduleRules.NormalizeDayOfWeek(schedule.DayOfWeek);
        _scheduleRules.ValidateTimeRange(schedule.StartTime, schedule.EndTime);

        await EnsureStylistExistsAsync(schedule.StylistId);
        await EnsureNoOverlapAsync(schedule.StylistId, normalizedDay, schedule.StartTime, schedule.EndTime);

        schedule.DayOfWeek = normalizedDay;

        _dbContext.Schedules.Add(schedule);
        await _dbContext.SaveChangesAsync();
        return schedule;
    }

    public async Task<Schedule> UpdateAsync(int id, Schedule schedule)
    {
        var normalizedDay = _scheduleRules.NormalizeDayOfWeek(schedule.DayOfWeek);
        _scheduleRules.ValidateTimeRange(schedule.StartTime, schedule.EndTime);

        await EnsureStylistExistsAsync(schedule.StylistId);

        var existing = await _dbContext.Schedules.FirstOrDefaultAsync(sh => sh.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro el horario con el id {id}.");
        }

        await EnsureNoOverlapAsync(schedule.StylistId, normalizedDay, schedule.StartTime, schedule.EndTime, id);

        existing.StylistId = schedule.StylistId;
        existing.DayOfWeek = normalizedDay;
        existing.StartTime = schedule.StartTime;
        existing.EndTime = schedule.EndTime;
        existing.IsAvailable = schedule.IsAvailable;

        await _dbContext.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _dbContext.Schedules.FirstOrDefaultAsync(sh => sh.Id == id);

        if (existing is null)
        {
            throw new EntityNotFoundException($"No se encontro el horario con el id {id}.");
        }

        _dbContext.Schedules.Remove(existing);
        await _dbContext.SaveChangesAsync();
    }

    private async Task EnsureStylistExistsAsync(int stylistId)
    {
        var exists = await _dbContext.Stylists.AnyAsync(s => s.Id == stylistId);

        if (!exists)
        {
            throw new EntityNotFoundException($"No se encontro el estilista con el id {stylistId}.");
        }
    }

    private async Task EnsureNoOverlapAsync(
        int stylistId,
        string normalizedDay,
        TimeSpan startTime,
        TimeSpan endTime,
        int? excludeId = null)
    {
        var sameStylistSchedules = await _dbContext.Schedules
            .AsNoTracking()
            .Where(sh =>
                sh.StylistId == stylistId &&
                (!excludeId.HasValue || sh.Id != excludeId.Value))
            .ToListAsync();

        var overlaps = sameStylistSchedules.Any(sh =>
            NormalizeSafeDay(sh.DayOfWeek) == normalizedDay &&
            _scheduleRules.HasOverlap(startTime, endTime, sh.StartTime, sh.EndTime));

        if (overlaps)
        {
            throw new DomainRuleException("El rango de horario choca con otro horario ya registrado para este estilista.");
        }
    }

    private string NormalizeSafeDay(string dayOfWeek)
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
}