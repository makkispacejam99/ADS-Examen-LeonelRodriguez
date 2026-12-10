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
public class ServicesController : ControllerBase
{
    private readonly IServiceItem _serviceItem;
    private readonly BillingRules _billingRules;

    public ServicesController(IServiceItem serviceItem, BillingRules billingRules)
    {
        _serviceItem = serviceItem;
        _billingRules = billingRules;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceResponseDto>>> GetAll(
        [FromQuery] int? categoryId = null,
        [FromQuery] string? search = null)
    {
        var services = await _serviceItem.GetAllAsync(categoryId, search);
        var response = services.Select(MapToResponseDto);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceResponseDto>> GetById(int id)
    {
        var service = await _serviceItem.GetByIdAsync(id);
        return Ok(MapToResponseDto(service));
    }

    [HttpPost]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<ActionResult<ServiceResponseDto>> Create([FromBody] CreateServiceDto dto)
    {
        var service = new Service
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            DurationMinutes = dto.DurationMinutes,
            ServiceCategoryId = dto.CategoryId
        };

        var created = await _serviceItem.CreateAsync(service);
        var response = MapToResponseDto(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<ActionResult<ServiceResponseDto>> Update(int id, [FromBody] UpdateServiceDto dto)
    {
        var service = new Service
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            DurationMinutes = dto.DurationMinutes,
            ServiceCategoryId = dto.CategoryId,
            IsActive = dto.IsActive
        };

        var updated = await _serviceItem.UpdateAsync(id, service);
        return Ok(MapToResponseDto(updated));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<IActionResult> Delete(int id)
    {
        await _serviceItem.DeleteAsync(id);
        return NoContent();
    }

    private ServiceResponseDto MapToResponseDto(Service service)
    {
        var taxAmount = _billingRules.CalculateIsvAmount(service.Price);
        var totalWithTax = _billingRules.CalculateTotalWithIsv(service.Price);

        return new ServiceResponseDto
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            Price = service.Price,
            TaxAmount = taxAmount,
            TotalWithTax = totalWithTax,
            Currency = BillingRules.CurrencyCode,
            DurationMinutes = service.DurationMinutes,
            CategoryId = service.ServiceCategoryId,
            CategoryName = service.ServiceCategory?.Name ?? string.Empty,
            IsActive = service.IsActive
        };
    }
}