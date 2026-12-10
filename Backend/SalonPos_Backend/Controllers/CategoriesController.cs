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
public class CategoriesController : ControllerBase
{
    private readonly ICategory _categoryService;

    public CategoriesController(ICategory categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceCategoryResponseDto>>> GetAll([FromQuery] string? search = null)
    {
        var categories = await _categoryService.GetAllAsync(search);
        var response = categories.Select(MapToResponseDto);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceCategoryResponseDto>> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        return Ok(MapToResponseDto(category));
    }

    [HttpPost]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<ActionResult<ServiceCategoryResponseDto>> Create([FromBody] CreateServiceCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        var created = await _categoryService.CreateAsync(category);
        var response = MapToResponseDto(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<ActionResult<ServiceCategoryResponseDto>> Update(int id, [FromBody] UpdateServiceCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        var updated = await _categoryService.UpdateAsync(id, category);
        return Ok(MapToResponseDto(updated));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRules.RoleAdminOrManager)]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);
        return NoContent();
    }

    private static ServiceCategoryResponseDto MapToResponseDto(Category category)
    {
        return new ServiceCategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };
    }
}