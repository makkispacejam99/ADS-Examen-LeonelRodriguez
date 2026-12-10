using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRules.RoleAdminOrManager)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ReportSummaryDto>> GetSummary(
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] string? paymentMethod = null,
        [FromQuery] int? stylistId = null)
    {
        var summary = await _reportService.GetSummaryAsync(fromDate, toDate, paymentMethod, stylistId);
        return Ok(summary);
    }

    [HttpGet("cancelled-appointments")]
    public async Task<ActionResult<CancelledAppointmentsAuditResponseDto>> GetCancelledAppointments(
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int? stylistId = null,
        [FromQuery] string? reason = null,
        [FromQuery] string? search = null)
    {
        var audit = await _reportService.GetCancelledAppointmentsAuditAsync(fromDate, toDate, stylistId, reason, search);
        return Ok(audit);
    }
}
