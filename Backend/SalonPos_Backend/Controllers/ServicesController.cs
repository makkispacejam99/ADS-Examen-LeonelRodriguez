using Microsoft.AspNetCore.Mvc;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.DTOs;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IServiceItemService _serviceItemService;
    private readonly BillingRules _billingRules;

    public ServicesController(IServiceItemService serviceItemService, BillingRules billingRules)
    {
        _serviceItemService = serviceItemService;
        _billingRules = billingRules;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceResponseDto>>> GetAll(
        [FromQuery] int? categoryId = null,
        [FromQuery] string? search = null)
    {
        var services = await _serviceItemService.GetAllAsync(categoryId, search);
        var response = services.Select(MapToResponseDto);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceResponseDto>> GetById(int id)
    {
        var service = await _serviceItemService.GetByIdAsync(id);
        return Ok(MapToResponseDto(service));
    }

    [HttpPost]
    public async Task<ActionResult<ServiceResponseDto>> Create([FromBody] CreateServiceDto dto)
    {
        var service = new Service
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            DurationMinutes = dto.DurationMinutes,
            ServiceCategoryId = dto.ServiceCategoryId
        };

        var created = await _serviceItemService.CreateAsync(service);
        var response = MapToResponseDto(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ServiceResponseDto>> Update(int id, [FromBody] UpdateServiceDto dto)
    {
        var service = new Service
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            DurationMinutes = dto.DurationMinutes,
            ServiceCategoryId = dto.ServiceCategoryId,
            IsActive = dto.IsActive
        };

        var updated = await _serviceItemService.UpdateAsync(id, service);
        return Ok(MapToResponseDto(updated));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _serviceItemService.DeleteAsync(id);
        return NoContent();
    }

    private ServiceResponseDto MapToResponseDto(Service service)
    {
        var taxAmount = _billingRules.CalculateTax(service.Price);
        var totalWithTax = _billingRules.CalculateTotalWithTax(service.Price);

        return new ServiceResponseDto
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            Price = service.Price,
            TaxAmount = taxAmount,
            TotalWithTax = totalWithTax,
            Currency = "L.",
            DurationMinutes = service.DurationMinutes,
            ServiceCategoryId = service.ServiceCategoryId,
            CategoryName = service.ServiceCategory?.Name ?? string.Empty,
            IsActive = service.IsActive
        };
    }
}