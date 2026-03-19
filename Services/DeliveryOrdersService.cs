using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class DeliveryOrdersService
{
    private readonly AppDbContext _db;

    public DeliveryOrdersService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DeliveryOrderDto> CreateAsync(
        int supplierId,
        DeliveryOrderCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        if (request.Details.Count == 0)
            throw new InvalidOperationException("Details cannot be empty.");

        var supplierExists = await _db.Suppliers
            .AsNoTracking()
            .AnyAsync(s => s.SupplierId == supplierId, cancellationToken);

        if (!supplierExists)
            throw new InvalidOperationException("Supplier does not exist.");

        var status = string.IsNullOrWhiteSpace(request.Status) ? "Pending" : request.Status.Trim();
        var orderDate = request.OrderDate ?? DateTime.UtcNow;

        // Validate products up-front.
        var productIds = request.Details.Select(d => d.ProductId).Distinct().ToList();
        var productsExistCount = await _db.Products
            .AsNoTracking()
            .CountAsync(p => productIds.Contains(p.ProductId), cancellationToken);

        if (productsExistCount != productIds.Count)
            throw new InvalidOperationException("One or more products in details do not exist.");

        var entity = new DeliveryOrder
        {
            SupplierId = supplierId,
            OrderDate = orderDate,
            Status = status,
            CreatedAt = DateTime.UtcNow
        };

        // Materialize details (so UnitCost/Quantity are stored).
        entity.Details = request.Details.Select(d => new DeliveryOrderDetail
        {
            ProductId = d.ProductId,
            Quantity = d.Quantity,
            UnitCost = d.UnitCost,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        _db.DeliveryOrders.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(entity.DeliveryOrderId, cancellationToken)
            ?? throw new InvalidOperationException("Delivery order created but could not be loaded.");
    }

    public async Task<List<DeliveryOrderDto>> GetForSupplierAsync(int supplierId, CancellationToken cancellationToken)
    {
        return await _db.DeliveryOrders
            .AsNoTracking()
            .Where(o => o.SupplierId == supplierId)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new DeliveryOrderDto
            {
                DeliveryOrderId = o.DeliveryOrderId,
                SupplierId = o.SupplierId,
                SupplierName = o.Supplier.SupplierName,
                OrderDate = o.OrderDate,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                Details = o.Details.Select(d => new DeliveryOrderDetailDto
                {
                    DeliveryOrderDetailId = d.DeliveryOrderDetailId,
                    ProductId = d.ProductId,
                    ProductName = d.Product.ProductName,
                    SKU = d.Product.SKU,
                    Quantity = d.Quantity,
                    UnitCost = d.UnitCost,
                    CreatedAt = d.CreatedAt
                }).ToList()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<DeliveryOrderDto?> GetByIdAsync(int deliveryOrderId, CancellationToken cancellationToken)
    {
        return await _db.DeliveryOrders
            .AsNoTracking()
            .Where(o => o.DeliveryOrderId == deliveryOrderId)
            .Select(o => new DeliveryOrderDto
            {
                DeliveryOrderId = o.DeliveryOrderId,
                SupplierId = o.SupplierId,
                SupplierName = o.Supplier.SupplierName,
                OrderDate = o.OrderDate,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                Details = o.Details.Select(d => new DeliveryOrderDetailDto
                {
                    DeliveryOrderDetailId = d.DeliveryOrderDetailId,
                    ProductId = d.ProductId,
                    ProductName = d.Product.ProductName,
                    SKU = d.Product.SKU,
                    Quantity = d.Quantity,
                    UnitCost = d.UnitCost,
                    CreatedAt = d.CreatedAt
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdateStatusAsync(int deliveryOrderId, string status, CancellationToken cancellationToken)
    {
        var entity = await _db.DeliveryOrders.FirstOrDefaultAsync(o => o.DeliveryOrderId == deliveryOrderId, cancellationToken);
        if (entity is null)
            return false;

        entity.Status = status.Trim();
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}

