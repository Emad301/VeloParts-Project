using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class CartService
{
    private readonly AppDbContext _db;

    public CartService(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddToCartAsync(
        int userId,
        int productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity must be greater than 0.");

        await using var dbTransaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        // Ensure product exists.
        var productExists = await _db.Products
            .AsNoTracking()
            .AnyAsync(p => p.ProductId == productId, cancellationToken);

        if (!productExists)
            throw new InvalidOperationException("Product does not exist.");

        // Get or create cart for the user.
        var cart = await _db.Carts
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is null)
        {
            cart = new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.Carts.Add(cart);
            await _db.SaveChangesAsync(cancellationToken);
        }

        // Upsert cart item.
        var item = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.CartId && ci.ProductId == productId, cancellationToken);

        if (item is null)
        {
            item = new CartItem
            {
                CartId = cart.CartId,
                ProductId = productId,
                Quantity = quantity,
                AddedAt = DateTime.UtcNow
            };

            _db.CartItems.Add(item);
        }
        else
        {
            item.Quantity += quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);
    }

    public async Task<bool> RemoveFromCartAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken)
    {
        await using var dbTransaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var cart = await _db.Carts
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is null)
            return false;

        var item = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.CartId && ci.ProductId == productId, cancellationToken);

        if (item is null)
            return false;

        _db.CartItems.Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);

        return true;
    }

    public async Task<bool> UpdateQuantityAsync(
        int userId,
        int productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity must be greater than 0.");

        var cart = await _db.Carts
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is null)
            return false;

        var item = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.CartId && ci.ProductId == productId, cancellationToken);

        if (item is null)
            return false;

        item.Quantity = quantity;
        cart.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<CartDto> GetCartAsync(int userId, CancellationToken cancellationToken)
    {
        // Load cart + items. Create an empty cart if none exists (simple UX).
        var cart = await _db.Carts
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is null)
        {
            cart = new Cart
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.Carts.Add(cart);
            await _db.SaveChangesAsync(cancellationToken);
        }

        var dto = await _db.CartItems
            .AsNoTracking()
            .Where(ci => ci.CartId == cart.CartId)
            .Select(ci => new CartItemDto
            {
                CartItemId = ci.CartItemId,
                ProductId = ci.ProductId,
                ProductName = ci.Product.ProductName,
                SKU = ci.Product.SKU,
                PartNumber = ci.Product.PartNumber,
                ImageUrl = ci.Product.ImageUrl,
                UnitPrice = ci.Product.UnitPrice,
                Quantity = ci.Quantity,
                AddedAt = ci.AddedAt
            })
            .OrderBy(i => i.AddedAt)
            .ToListAsync(cancellationToken);

        return new CartDto
        {
            CartId = cart.CartId,
            UserId = cart.UserId,
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt,
            Items = dto,
            TotalQuantity = dto.Sum(i => i.Quantity)
        };
    }
}

