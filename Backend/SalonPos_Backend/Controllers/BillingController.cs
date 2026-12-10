using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRules.RoleFrontDesk)]
public class BillingController : ControllerBase
{
    private readonly IBillingService _billingService;

    public BillingController(IBillingService billingService)
    {
        _billingService = billingService;
    }

    [HttpGet("sales")]
    public async Task<ActionResult<List<SaleHistoryItemDto>>> GetSalesHistory(
        [FromQuery] string? status = null,
        [FromQuery] string? paymentMethod = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] string? search = null,
        [FromQuery] int? stylistId = null,
        [FromQuery] string? type = null)
    {
        var sales = await _billingService.GetSalesHistoryAsync(status, paymentMethod, fromDate, toDate, search, stylistId, type);
        return Ok(sales);
    }

    [HttpPost("sales")]
    public async Task<ActionResult<SaleResponseDto>> CreateSale([FromBody] CreateSaleRequestDto request)
    {
        var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsedUserId) ? parsedUserId : (int?)null;
        var result = await _billingService.CreateSaleAsync(request, userId);
        return CreatedAtAction(nameof(GetSaleById), new { saleId = result.Id }, result);
    }

    [HttpGet("sales/{saleId:int}")]
    public async Task<ActionResult<SaleResponseDto>> GetSaleById(int saleId)
    {
        var sale = await _billingService.GetSaleByIdAsync(saleId);
        if (sale is null)
        {
            return NotFound();
        }

        return Ok(sale);
    }

    [HttpPost("sales/{saleId:int}/void")]
    public async Task<ActionResult<VoidSaleResponseDto>> VoidSale(
        int saleId,
        [FromBody] VoidSaleRequestDto request)
    {
        var result = await _billingService.VoidSaleAsync(saleId, request);
        return Ok(result);
    }

    [HttpPost("appointments/{appointmentId:int}/cancel")]
    public async Task<ActionResult<CancelAppointmentResponseDto>> CancelAppointment(
        int appointmentId,
        [FromBody] CancelAppointmentRequestDto request)
    {
        var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsedUserId) ? parsedUserId : (int?)null;
        var result = await _billingService.CancelAppointmentAsync(appointmentId, request, userId);
        return Ok(result);
    }
}