using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalonPos_Backend.Logic.Domain;
using SalonPos_Backend.Logic.Dtos;
using SalonPos_Backend.Logic.Interfaces;

namespace SalonPos_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRules.RoleFrontDesk)]
public class StockController : ControllerBase
{
    private readonly IStockService _inventoryService;

    public StockController(IStockService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet("suppliers")]
    public async Task<ActionResult<List<SupplierResponseDto>>> GetSuppliers([FromQuery] bool? onlyActive = null)
    {
        var suppliers = await _inventoryService.GetSuppliersAsync(onlyActive);
        return Ok(suppliers);
    }

    [HttpPost("suppliers")]
    public async Task<ActionResult<SupplierResponseDto>> CreateSupplier([FromBody] CreateSupplierRequestDto request)
    {
        var created = await _inventoryService.CreateSupplierAsync(request);
        return CreatedAtAction(nameof(GetSuppliers), new { id = created.Id }, created);
    }

    [HttpGet("products")]
    public async Task<ActionResult<List<ProductResponseDto>>> GetProducts(
        [FromQuery] string? category = null,
        [FromQuery] bool? onlyActive = null)
    {
        var products = await _inventoryService.GetProductsAsync(category, onlyActive);
        return Ok(products);
    }

    [HttpGet("products/low-stock")]
    public async Task<ActionResult<List<ProductResponseDto>>> GetLowStockProducts()
    {
        var products = await _inventoryService.GetLowStockProductsAsync();
        return Ok(products);
    }

    [HttpPost("products")]
    public async Task<ActionResult<ProductResponseDto>> CreateProduct([FromBody] CreateProductRequestDto request)
    {
        var created = await _inventoryService.CreateProductAsync(request);
        return CreatedAtAction(nameof(GetProducts), new { id = created.Id }, created);
    }

    [HttpPost("products/{productId:int}/adjust-stock")]
    public async Task<ActionResult<ProductResponseDto>> AdjustStock(
        int productId,
        [FromBody] AdjustStockRequestDto request)
    {
        var updated = await _inventoryService.AdjustStockAsync(productId, request);
        return Ok(updated);
    }

    [HttpGet("restocks")]
    public async Task<ActionResult<List<RestockResponseDto>>> GetRestockRequests([FromQuery] string? status = null)
    {
        var list = await _inventoryService.GetRestockRequestsAsync(status);
        return Ok(list);
    }

    [HttpPost("restocks")]
    public async Task<ActionResult<RestockResponseDto>> CreateRestockRequest([FromBody] CreateRestockRequestDto request)
    {
        var created = await _inventoryService.CreateRestockRequestAsync(request);
        return CreatedAtAction(nameof(GetRestockRequests), new { id = created.Id }, created);
    }

    [HttpPost("restocks/{restockId:int}/receive")]
    public async Task<ActionResult<RestockResponseDto>> ReceiveRestockRequest(int restockId)
    {
        var received = await _inventoryService.ReceiveRestockRequestAsync(restockId);
        return Ok(received);
    }
}