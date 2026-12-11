using InventoryService.Api.Models;
using InventoryService.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        return Ok(await _inventoryService.GetAllInventoryAsync(ct));
    }

    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetByProduct(int productId, CancellationToken ct)
    {
        var item = await _inventoryService.GetInventoryByProductIdAsync(productId, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInventoryItemRequest request, CancellationToken ct)
    {
        try
        {
            var item = await _inventoryService.CreateInventoryItemAsync(request, ct);
            return CreatedAtAction(nameof(GetByProduct), new { productId = item.ProductId }, item);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPut("product/{productId:int}")]
    public async Task<IActionResult> Update(int productId, [FromBody] UpdateInventoryItemRequest request, CancellationToken ct)
    {
        try
        {
            var item = await _inventoryService.UpdateInventoryItemAsync(productId, request, ct);
            return item is null ? NotFound() : Ok(item);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("product/{productId:int}/restock")]
    public async Task<IActionResult> Restock(int productId, [FromBody] RestockRequest request, CancellationToken ct)
    {
        try
        {
            var item = await _inventoryService.RestockAsync(productId, request.Quantity, ct);
            return Ok(item);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpPost("product/{productId:int}/deduct")]
    public async Task<IActionResult> Deduct(int productId, [FromBody] DeductStockRequest request, CancellationToken ct)
    {
        try
        {
            var item = await _inventoryService.DeductStockAsync(productId, request.Quantity, ct);
            return Ok(item);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock(CancellationToken ct)
    {
        return Ok(await _inventoryService.GetLowStockItemsAsync(ct));
    }
}
