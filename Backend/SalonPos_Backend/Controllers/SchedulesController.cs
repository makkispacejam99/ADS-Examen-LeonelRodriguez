using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.DTOs;
using SalonPos_Backend.Logic.Exceptions;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SchedulesController : ControllerBase
{
    private readonly IScheduleService _scheduleService;

    public SchedulesController(IScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ScheduleResponseDto>>> GetAll([FromQuery] int? stylistId = null)
    {
        var schedules = await _scheduleService.GetAllAsync(stylistId);
        return Ok(schedules.Select(MapToResponseDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ScheduleResponseDto>> GetById(int id)
    {
        var schedule = await _scheduleService.GetByIdAsync(id);
        return Ok(MapToResponseDto(schedule));
    }

    [HttpPost]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<ActionResult<ScheduleResponseDto>> Create([FromBody] CreateScheduleDto dto)
    {
        var schedule = MapToEntity(dto);
        var created = await _scheduleService.CreateAsync(schedule);
        var response = MapToResponseDto(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<ActionResult<ScheduleResponseDto>> Update(int id, [FromBody] UpdateScheduleDto dto)
    {
        var schedule = MapToEntity(dto);
        var updated = await _scheduleService.UpdateAsync(id, schedule);
        return Ok(MapToResponseDto(updated));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<IActionResult> Delete(int id)
    {
        await _scheduleService.DeleteAsync(id);
        return NoContent();
    }

    private static Schedule MapToEntity(CreateScheduleDto dto)
    {
        return new Schedule
        {
            StylistId = dto.StylistId,
            DayOfWeek = dto.DayOfWeek,
            StartTime = ParseTime(dto.StartTime, "inicio"),
            EndTime = ParseTime(dto.EndTime, "fin")
        };
    }

    private static TimeSpan ParseTime(string value, string fieldLabel)
    {
        string[] formats = ["hh\\:mm\\:ss", "hh\\:mm", "H\\:mm\\:ss", "H\\:mm"];
        if (!TimeSpan.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, out var parsed))
        {
            throw new DomainRuleException($"La hora de {fieldLabel} no tiene un formato valido (use HH:mm o HH:mm:ss, ej. 09:00:00).");
        }

        return parsed;
    }

    private static ScheduleResponseDto MapToResponseDto(Schedule schedule)
    {
        return new ScheduleResponseDto
        {
            Id = schedule.Id,
            StylistId = schedule.StylistId,
            StylistName = schedule.Stylist?.FullName ?? string.Empty,
            DayOfWeek = schedule.DayOfWeek,
            StartTime = schedule.StartTime.ToString(@"hh\:mm\:ss"),
            EndTime = schedule.EndTime.ToString(@"hh\:mm\:ss")
        };
    }
}