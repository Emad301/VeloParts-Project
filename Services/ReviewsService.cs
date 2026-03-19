using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class ReviewsService
{
    private readonly AppDbContext _db;

    public ReviewsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ReviewDto> AddReviewAsync(
        int userId,
        int productId,
        AddReviewRequestDto request,
        CancellationToken cancellationToken)
    {
        var userExists = await _db.Users
            .AsNoTracking()
            .AnyAsync(u => u.UserId == userId, cancellationToken);

        if (!userExists)
            throw new InvalidOperationException("User does not exist.");

        var productExists = await _db.Products
            .AsNoTracking()
            .AnyAsync(p => p.ProductId == productId, cancellationToken);

        if (!productExists)
            throw new InvalidOperationException("Product does not exist.");

        var review = new Review
        {
            UserId = userId,
            ProductId = productId,
            Rating = request.Rating,
            Comment = request.Comment,
            IsVerified = false,
            CreatedAt = DateTime.UtcNow
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync(cancellationToken);

        return new ReviewDto
        {
            ReviewId = review.ReviewId,
            UserId = userId,
            Username = await _db.Users
                .AsNoTracking()
                .Where(u => u.UserId == userId)
                .Select(u => u.Username)
                .FirstAsync(cancellationToken),
            ProductId = productId,
            Rating = review.Rating,
            Comment = review.Comment,
            IsVerified = review.IsVerified,
            CreatedAt = review.CreatedAt
        };
    }

    public async Task<List<ReviewDto>> GetReviewsForProductAsync(int productId, CancellationToken cancellationToken)
    {
        return await _db.Reviews
            .AsNoTracking()
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto
            {
                ReviewId = r.ReviewId,
                UserId = r.UserId,
                Username = r.User.Username,
                ProductId = r.ProductId,
                Rating = r.Rating,
                Comment = r.Comment,
                IsVerified = r.IsVerified,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}

