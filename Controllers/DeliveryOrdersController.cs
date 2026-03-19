using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api")]
public class DeliveryOrdersController : ControllerBase
{
    private readonly DeliveryOrdersService _service;

    public DeliveryOrdersController(DeliveryOrdersService service)
    {
        _service = service;
    }

    // Create delivery order from a supplier.
    [HttpPost("suppliers/{supplierId:int}/delivery-orders")]
    public async Task<ActionResult<DeliveryOrderDto>> Create(
        [FromRoute] int supplierId,
        [FromBody] DeliveryOrderCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await _service.CreateAsync(supplierId, request, cancellationToken);
        return Ok(created);
    }

    // List delivery orders for a supplier (with details).
    [HttpGet("suppliers/{supplierId:int}/delivery-orders")]
    public async Task<ActionResult<List<DeliveryOrderDto>>> GetForSupplier(
        [FromRoute] int supplierId,
        CancellationToken cancellationToken)
    {
        var orders = await _service.GetForSupplierAsync(supplierId, cancellationToken);
        return Ok(orders);
    }

    // Get delivery order by id (with details).
    [HttpGet("delivery-orders/{deliveryOrderId:int}")]
    public async Task<ActionResult<DeliveryOrderDto>> GetById(
        [FromRoute] int deliveryOrderId,
        CancellationToken cancellationToken)
    {
        var order = await _service.GetByIdAsync(deliveryOrderId, cancellationToken);
        return order is null ? NotFound() : Ok(order);
    }

    // Track/update delivery status.
    [HttpPut("delivery-orders/{deliveryOrderId:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        [FromRoute] int deliveryOrderId,
        [FromBody] UpdateDeliveryOrderStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        var updated = await _service.UpdateStatusAsync(deliveryOrderId, request.Status, cancellationToken);
        return updated ? NoContent() : NotFound();
    }
}

