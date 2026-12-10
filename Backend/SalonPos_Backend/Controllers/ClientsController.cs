using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonPos_Backend.Data.Models;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.DTOs;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRules.RoleFrontDesk)]
public class ClientsController : ControllerBase
{
    private readonly IClient _clientService;

    public ClientsController(IClient clientService)
    {
        _clientService = clientService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientResponseDto>>> GetAll([FromQuery] string? search = null)
    {
        var clients = await _clientService.GetAllAsync(search);
        var response = clients.Select(MapToResponseDto);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientResponseDto>> GetById(int id)
    {
        var client = await _clientService.GetByIdAsync(id);
        return Ok(MapToResponseDto(client));
    }

    [HttpPost]
    public async Task<ActionResult<ClientResponseDto>> Create([FromBody] CreateClientDto dto)
    {
        var client = new Client
        {
            FullName = dto.FullName,
            Phone = dto.Phone,
            Email = dto.Email
        };

        var created = await _clientService.CreateAsync(client);
        var response = MapToResponseDto(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClientResponseDto>> Update(int id, [FromBody] UpdateClientDto dto)
    {
        var client = new Client
        {
            FullName = dto.FullName,
            Phone = dto.Phone,
            Email = dto.Email,
            IsActive = dto.IsActive
        };

        var updated = await _clientService.UpdateAsync(id, client);
        return Ok(MapToResponseDto(updated));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _clientService.DeleteAsync(id);
        return NoContent();
    }

    private static ClientResponseDto MapToResponseDto(Client client)
    {
        return new ClientResponseDto
        {
            Id = client.Id,
            FullName = client.FullName,
            Phone = client.Phone,
            Email = client.Email,
            CreatedAt = client.CreatedAt,
            IsActive = client.IsActive
        };
    }
}