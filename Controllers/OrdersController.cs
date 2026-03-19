using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api")]
public class OrdersController : ControllerBase
{
    private readonly OrdersService _ordersService;

    public OrdersController(OrdersService ordersService)
    {
        _ordersService = ordersService;
    }

    // Create an order from the user's current cart.
    [Authorize]
    [HttpPost("users/{userId:int}/orders/from-cart")]
    public async Task<ActionResult<OrderDto>> CreateFromCart(
        [FromRoute] int userId,
        [FromBody] CreateOrderFromCartRequestDto request,
        CancellationToken cancellationToken)
    {
        var targetUserId = GetAuthenticatedUserId();
        var order = await _ordersService.CreateOrderFromCartAsync(targetUserId, request, cancellationToken);
        return Ok(order);
    }

    // List orders for a user.
    [Authorize]
    [HttpGet("users/{userId:int}/orders")]
    public async Task<ActionResult<List<OrderDto>>> GetOrdersForUser(
        [FromRoute] int userId,
        CancellationToken cancellationToken)
    {
        var targetUserId = GetAuthenticatedUserId();
        var orders = await _ordersService.GetOrdersForUserAsync(targetUserId, cancellationToken);
        return Ok(orders);
    }

    // Get a specific order with details.
    [Authorize]
    [HttpGet("orders/{orderId:int}")]
    public async Task<ActionResult<OrderDto>> GetOrder([FromRoute] int orderId, CancellationToken cancellationToken)
    {
        var order = await _ordersService.GetOrderByIdAsync(orderId, cancellationToken);
        if (order is null) return NotFound();

        var targetUserId = GetAuthenticatedUserId();
        if (order.CustomerId != targetUserId) return Forbid();

        return Ok(order);
    }

    // List available order statuses.
    [HttpGet("order-statuses")]
    public async Task<ActionResult<List<OrderStatusDto>>> GetOrderStatuses(CancellationToken cancellationToken)
    {
        var statuses = await _ordersService.GetOrderStatusesAsync(cancellationToken);
        return Ok(statuses);
    }

    // Update status (track order status).
    [Authorize]
    [HttpPut("orders/{orderId:int}/status")]
    public async Task<IActionResult> UpdateOrderStatus(
        [FromRoute] int orderId,
        [FromBody] UpdateOrderStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        var order = await _ordersService.GetOrderByIdAsync(orderId, cancellationToken);
        if (order is null) return NotFound();

        var targetUserId = GetAuthenticatedUserId();
        if (order.CustomerId != targetUserId) return Forbid();

        var updated = await _ordersService.UpdateOrderStatusAsync(orderId, request.StatusId, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    private int GetAuthenticatedUserId()
    {
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (int.TryParse(sub, out var userId))
            return userId;

        var nameId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(nameId, out userId))
            return userId;

        throw new InvalidOperationException("Authenticated user id claim is missing.");
    }
}

