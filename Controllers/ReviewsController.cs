using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api/users/{userId:int}")]
public class ReviewsController : ControllerBase
{
    private readonly ReviewsService _service;

    public ReviewsController(ReviewsService service)
    {
        _service = service;
    }

    // Add a review for a product.
    [HttpPost("products/{productId:int}/reviews")]
    public async Task<ActionResult<ReviewDto>> Add(
        [FromRoute] int userId,
        [FromRoute] int productId,
        [FromBody] AddReviewRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var review = await _service.AddReviewAsync(userId, productId, request, cancellationToken);
            return Ok(review);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Get reviews for a product (simple rating system support).
    [HttpGet("products/{productId:int}/reviews")]
    public async Task<ActionResult<List<ReviewDto>>> GetForProduct(
        [FromRoute] int productId,
        CancellationToken cancellationToken)
    {
        var reviews = await _service.GetReviewsForProductAsync(productId, cancellationToken);
        return Ok(reviews);
    }
}

