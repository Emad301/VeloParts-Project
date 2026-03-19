using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api/users/{userId:int}/cart")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService)
    {
        _cartService = cartService;
    }

    // Add a product to the user's cart.
    [HttpPost("items")]
    public async Task<IActionResult> AddToCart(
        [FromRoute] int userId,
        [FromBody] AddToCartRequestDto request,
        CancellationToken cancellationToken)
    {
        var targetUserId = GetAuthenticatedUserId();
        try
        {
            await _cartService.AddToCartAsync(targetUserId, request.ProductId, request.Quantity, cancellationToken);
            return Ok(new { message = "Added to cart" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Remove a product from the cart.
    [HttpDelete("items/{productId:int}")]
    public async Task<IActionResult> RemoveFromCart(
        [FromRoute] int userId,
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        var targetUserId = GetAuthenticatedUserId();
        var removed = await _cartService.RemoveFromCartAsync(targetUserId, productId, cancellationToken);
        return removed ? NoContent() : NotFound();
    }

    // Update quantity of a product in the cart.
    [HttpPut("items/{productId:int}")]
    public async Task<IActionResult> UpdateQuantity(
        [FromRoute] int userId,
        [FromRoute] int productId,
        [FromBody] UpdateCartQuantityRequestDto request,
        CancellationToken cancellationToken)
    {
        var targetUserId = GetAuthenticatedUserId();
        var updated = await _cartService.UpdateQuantityAsync(targetUserId, productId, request.Quantity, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    // Get the user's cart including items.
    [HttpGet]
    public async Task<ActionResult<CartDto>> GetUserCart(
        [FromRoute] int userId,
        CancellationToken cancellationToken)
    {
        var targetUserId = GetAuthenticatedUserId();
        var cart = await _cartService.GetCartAsync(targetUserId, cancellationToken);
        return Ok(cart);
    }

    private int GetAuthenticatedUserId()
    {
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (int.TryParse(sub, out var userId))
            return userId;

        // Fallback for some claim mapping scenarios.
        var nameId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(nameId, out userId))
            return userId;

        throw new InvalidOperationException("Authenticated user id claim is missing.");
    }
}

