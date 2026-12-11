using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.DTOs;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetAll(
        [FromQuery] DateTime? date = null,
        [FromQuery] int? stylistId = null,
        [FromQuery] int? clientId = null)
    {
        var appointments = await _appointmentService.GetAllAsync(date, stylistId, clientId);
        return Ok(appointments.Select(MapToResponseDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentResponseDto>> GetById(int id)
    {
        var appointment = await _appointmentService.GetByIdAsync(id);
        return Ok(MapToResponseDto(appointment));
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentResponseDto>> Create([FromBody] CreateAppointmentDto dto)
    {
        var created = await _appointmentService.CreateAsync(dto);
        var response = MapToResponseDto(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<AppointmentResponseDto>> UpdateStatus(int id, [FromBody] UpdateAppointmentStatusDto dto)
    {
        var updated = await _appointmentService.UpdateStatusAsync(id, dto.Status);
        return Ok(MapToResponseDto(updated));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<IActionResult> Delete(int id)
    {
        await _appointmentService.DeleteAsync(id);
        return NoContent();
    }

    private static AppointmentResponseDto MapToResponseDto(Appointment appointment)
    {
        return new AppointmentResponseDto
        {
            Id = appointment.Id,
            AppointmentDate = appointment.AppointmentDate,
            Status = appointment.Status,
            TotalAmount = appointment.TotalAmount,
            Notes = appointment.Notes,
            CancellationReason = appointment.CancellationReason,
            CancellationNotes = appointment.CancellationNotes,
            ClientId = appointment.ClientId,
            ClientName = appointment.Client?.FullName ?? string.Empty,
            StylistId = appointment.StylistId,
            StylistName = appointment.Stylist?.FullName ?? string.Empty,
            Details = appointment.Details.Select(d => new AppointmentDetailItemDto
            {
                Id = d.Id,
                ServiceId = d.ServiceId,
                ServiceName = d.Service?.Name ?? string.Empty,
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice,
                Subtotal = d.Subtotal,
                DurationMinutes = d.Service?.DurationMinutes ?? AppointmentRules.SlotIncrementMinutes
            }).ToList()
        };
    }
}