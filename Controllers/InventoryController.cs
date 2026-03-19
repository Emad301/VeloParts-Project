using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService _inventoryService;

    public InventoryController(InventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    // Warehouses (minimal endpoints needed by inventory)
    [HttpPost("warehouses")]
    public async Task<ActionResult<object>> AddWarehouse(
        [FromBody] WarehouseCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        var warehouseId = await _inventoryService.AddWarehouseAsync(request, cancellationToken);
        return Created(string.Empty, new { warehouseId });
    }

    [HttpGet("warehouses")]
    public async Task<ActionResult<List<WarehouseDto>>> GetWarehouses(CancellationToken cancellationToken)
    {
        var warehouses = await _inventoryService.GetWarehousesAsync(cancellationToken);
        return Ok(warehouses);
    }

    // Inventory tracking
    [HttpGet("inventories")]
    public async Task<ActionResult<List<InventoryDto>>> GetAllInventories(CancellationToken cancellationToken)
    {
        var inventories = await _inventoryService.GetInventoriesAsync(cancellationToken);
        return Ok(inventories);
    }

    [HttpGet("inventories/{warehouseId:int}/{productId:int}")]
    public async Task<ActionResult<InventoryDto>> GetInventory(
        [FromRoute] int warehouseId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        var inventory = await _inventoryService.GetInventoryAsync(productId, warehouseId, cancellationToken);
        return inventory is null ? NotFound() : Ok(inventory);
    }

    // Update stock + log every transaction.
    [HttpPost("inventory/adjust")]
    public async Task<ActionResult<InventoryAdjustmentResponseDto>> AdjustStock(
        [FromBody] InventoryAdjustmentRequestDto request,
        CancellationToken cancellationToken)
    {
        var response = await _inventoryService.AdjustStockAsync(request, cancellationToken);
        return Ok(response);
    }
}

