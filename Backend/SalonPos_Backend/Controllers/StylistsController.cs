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
public class StylistsController : ControllerBase
{
    private readonly IStylistService _stylistService;

    public StylistsController(IStylistService stylistService)
    {
        _stylistService = stylistService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StylistResponseDto>>> GetAll([FromQuery] string? search = null)
    {
        var stylists = await _stylistService.GetAllAsync(search);
        return Ok(stylists.Select(MapToResponseDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StylistResponseDto>> GetById(int id)
    {
        var stylist = await _stylistService.GetByIdAsync(id);
        return Ok(MapToResponseDto(stylist));
    }

    [HttpPost]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<ActionResult<StylistResponseDto>> Create([FromBody] CreateStylistDto dto)
    {
        var stylist = new Stylist
        {
            FullName = dto.FullName,
            Specialty = dto.Specialty
        };

        var created = await _stylistService.CreateAsync(stylist);
        var response = MapToResponseDto(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<ActionResult<StylistResponseDto>> Update(int id, [FromBody] UpdateStylistDto dto)
    {
        var stylist = new Stylist
        {
            FullName = dto.FullName,
            Specialty = dto.Specialty,
            IsActive = dto.IsActive
        };

        var updated = await _stylistService.UpdateAsync(id, stylist);
        return Ok(MapToResponseDto(updated));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<IActionResult> Delete(int id)
    {
        await _stylistService.DeleteAsync(id);
        return NoContent();
    }

    private static StylistResponseDto MapToResponseDto(Stylist stylist)
    {
        return new StylistResponseDto
        {
            Id = stylist.Id,
            FullName = stylist.FullName,
            Specialty = stylist.Specialty,
            IsActive = stylist.IsActive
        };
    }
}