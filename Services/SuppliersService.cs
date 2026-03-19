using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class SuppliersService
{
    private readonly AppDbContext _db;

    public SuppliersService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> AddAsync(SupplierCreateRequestDto request, CancellationToken cancellationToken)
    {
        var entity = new Supplier
        {
            SupplierName = request.SupplierName.Trim(),
            ContactPerson = request.ContactPerson,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            TaxNumber = request.TaxNumber,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Suppliers.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return entity.SupplierId;
    }

    public async Task<bool> UpdateAsync(int supplierId, SupplierUpdateRequestDto request, CancellationToken cancellationToken)
    {
        var entity = await _db.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == supplierId, cancellationToken);
        if (entity is null)
            return false;

        entity.SupplierName = request.SupplierName.Trim();
        entity.ContactPerson = request.ContactPerson;
        entity.Email = request.Email;
        entity.Phone = request.Phone;
        entity.Address = request.Address;
        entity.TaxNumber = request.TaxNumber;
        if (request.IsActive.HasValue)
            entity.IsActive = request.IsActive.Value;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int> LinkProductsAsync(int supplierId, SupplierLinkProductsRequestDto request, CancellationToken cancellationToken)
    {
        if (request.ProductIds.Count == 0)
            throw new InvalidOperationException("ProductIds must contain at least one item.");

        if (request.ProductIds.Any(id => id <= 0))
            throw new InvalidOperationException("All product ids must be positive integers.");

        var supplierExists = await _db.Suppliers
            .AsNoTracking()
            .AnyAsync(s => s.SupplierId == supplierId, cancellationToken);

        if (!supplierExists)
            throw new InvalidOperationException("Supplier does not exist.");

        // Ensure all products exist first (simple integrity check).
        var distinctProductIds = request.ProductIds.Distinct().ToList();

        var existingProductCount = await _db.Products
            .AsNoTracking()
            .CountAsync(p => distinctProductIds.Contains(p.ProductId), cancellationToken);

        if (existingProductCount != distinctProductIds.Count)
            throw new InvalidOperationException("One or more products do not exist.");

        var products = await _db.Products
            .Where(p => distinctProductIds.Contains(p.ProductId))
            .ToListAsync(cancellationToken);

        foreach (var p in products)
            p.SupplierId = supplierId;

        await _db.SaveChangesAsync(cancellationToken);
        return products.Count;
    }
}

