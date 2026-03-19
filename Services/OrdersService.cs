using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class OrdersService
{
    private readonly AppDbContext _db;

    public OrdersService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<OrderDto> CreateOrderFromCartAsync(
        int userId,
        CreateOrderFromCartRequestDto request,
        CancellationToken cancellationToken)
    {
        // Orders are created transactionally from cart items.
        await using var dbTransaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        // Ensure default statuses exist so we can always set an initial status.
        var pendingStatus = await EnsureStatusExistsAsync("Pending", cancellationToken);

        var cart = await _db.Carts
            .Include(c => c.Items)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is null)
            throw new InvalidOperationException("Cart not found for this user.");

        if (!cart.Items.Any())
            throw new InvalidOperationException("Cart is empty.");

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            OrderDate = DateTime.UtcNow,
            ShippingAddress = request.ShippingAddress.Trim(),

            IsPaid = false,
            CustomerId = userId,
            StatusId = pendingStatus.StatusId,

            CreatedAt = DateTime.UtcNow
        };

        var details = cart.Items.Select(ci =>
        {
            var lineTotal = ci.Quantity * ci.Product.UnitPrice;
            return new OrderDetail
            {
                ProductId = ci.ProductId,
                Quantity = ci.Quantity,
                UnitPrice = ci.Product.UnitPrice,
                Discount = 0m,
                LineTotal = lineTotal
            };
        }).ToList();

        var subTotal = details.Sum(d => d.LineTotal);
        var discountAmount = details.Sum(d => d.Discount);
        var taxAmount = 0m;
        var totalAmount = subTotal + taxAmount - discountAmount;

        order.SubTotal = subTotal;
        order.DiscountAmount = discountAmount;
        order.TaxAmount = taxAmount;
        order.TotalAmount = totalAmount;

        order.OrderDetails = details;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        // Clear cart after order is placed.
        _db.CartItems.RemoveRange(cart.Items);
        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        await dbTransaction.CommitAsync(cancellationToken);

        return await GetOrderByIdAsync(order.OrderId, cancellationToken)
               ?? throw new InvalidOperationException("Order created but cannot be loaded.");
    }

    public async Task<List<OrderDto>> GetOrdersForUserAsync(int userId, CancellationToken cancellationToken)
    {
        return await _db.Orders
            .AsNoTracking()
            .Where(o => o.CustomerId == userId)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                OrderNumber = o.OrderNumber,
                OrderDate = o.OrderDate,
                ShippingAddress = o.ShippingAddress,
                SubTotal = o.SubTotal,
                TaxAmount = o.TaxAmount,
                DiscountAmount = o.DiscountAmount,
                TotalAmount = o.TotalAmount,
                IsPaid = o.IsPaid,
                CustomerId = o.CustomerId,
                StatusId = o.StatusId,
                StatusName = o.Status.StatusName,
                CreatedAt = o.CreatedAt,
                Details = new List<OrderDetailDto>()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int orderId, CancellationToken cancellationToken)
    {
        return await _db.Orders
            .AsNoTracking()
            .Where(o => o.OrderId == orderId)
            .Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                OrderNumber = o.OrderNumber,
                OrderDate = o.OrderDate,
                ShippingAddress = o.ShippingAddress,
                SubTotal = o.SubTotal,
                TaxAmount = o.TaxAmount,
                DiscountAmount = o.DiscountAmount,
                TotalAmount = o.TotalAmount,
                IsPaid = o.IsPaid,
                CustomerId = o.CustomerId,
                StatusId = o.StatusId,
                StatusName = o.Status.StatusName,
                CreatedAt = o.CreatedAt,
                Details = o.OrderDetails.Select(d => new OrderDetailDto
                {
                    OrderDetailId = d.OrderDetailId,
                    ProductId = d.ProductId,
                    ProductName = d.Product.ProductName,
                    SKU = d.Product.SKU,
                    PartNumber = d.Product.PartNumber,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    Discount = d.Discount,
                    LineTotal = d.LineTotal
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<OrderStatusDto>> GetOrderStatusesAsync(CancellationToken cancellationToken)
    {
        return await _db.OrderStatuses
            .AsNoTracking()
            .OrderBy(s => s.StatusName)
            .Select(s => new OrderStatusDto
            {
                StatusId = s.StatusId,
                StatusName = s.StatusName
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> UpdateOrderStatusAsync(int orderId, int statusId, CancellationToken cancellationToken)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);
        if (order is null)
            return false;

        var statusExists = await _db.OrderStatuses.AnyAsync(s => s.StatusId == statusId, cancellationToken);
        if (!statusExists)
            throw new InvalidOperationException("Order status does not exist.");

        order.StatusId = statusId;
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    private async Task<OrderStatus> EnsureStatusExistsAsync(string statusName, CancellationToken cancellationToken)
    {
        var normalized = statusName.Trim();

        var existing = await _db.OrderStatuses.FirstOrDefaultAsync(
            s => s.StatusName == normalized,
            cancellationToken);

        if (existing is not null)
            return existing;

        var created = new OrderStatus
        {
            StatusName = normalized,
            CreatedAt = DateTime.UtcNow
        };

        _db.OrderStatuses.Add(created);
        await _db.SaveChangesAsync(cancellationToken);

        return created;
    }

    private static string GenerateOrderNumber()
    {
        // Simple, human-readable unique-ish format.
        return $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N[..6]}";
    }
}

