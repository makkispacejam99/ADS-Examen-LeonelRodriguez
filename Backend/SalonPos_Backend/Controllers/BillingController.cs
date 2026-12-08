using Microsoft.AspNetCore.Mvc;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillingController : ControllerBase
{
    private readonly IBillingService _billingService;

    public BillingController(IBillingService billingService)
    {
        _billingService = billingService;
    }

    [HttpPost("sales")]
    public async Task<ActionResult<SaleResponseDto>> CreateSale([FromBody] CreateSaleRequestDto request)
    {
        var result = await _billingService.CreateSaleAsync(request);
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

    [HttpPost("appointments/{appointmentId:int}/cancel")]
    public async Task<ActionResult<CancelAppointmentResponseDto>> CancelAppointment(
        int appointmentId,
        [FromBody] CancelAppointmentRequestDto request)
    {
        var result = await _billingService.CancelAppointmentAsync(appointmentId, request);
        return Ok(result);
    }
}