using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class ProductsService
{
    private readonly AppDbContext _db;

    public ProductsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> AddAsync(ProductCreateRequestDto request, CancellationToken cancellationToken)
    {
        var categoryExists = await _db.Categories
            .AsNoTracking()
            .AnyAsync(c => c.CategoryId == request.CategoryId, cancellationToken);

        if (!categoryExists)
            throw new InvalidOperationException("Category does not exist.");

        var supplierExists = await _db.Suppliers
            .AsNoTracking()
            .AnyAsync(s => s.SupplierId == request.SupplierId, cancellationToken);

        if (!supplierExists)
            throw new InvalidOperationException("Supplier does not exist.");

        var entity = new Product
        {
            ProductName = request.ProductName.Trim(),
            SKU = request.SKU.Trim(),
            PartNumber = request.PartNumber.Trim(),
            Description = request.Description,
            UnitPrice = request.UnitPrice,
            CostPrice = request.CostPrice,
            ImageUrl = request.ImageUrl,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,

            CategoryId = request.CategoryId,
            SupplierId = request.SupplierId
        };

        _db.Products.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return entity.ProductId;
    }

    public async Task<List<ProductDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        // Project directly to DTO to keep the service simple.
        return await _db.Products
            .AsNoTracking()
            .OrderBy(p => p.ProductName)
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                SKU = p.SKU,
                PartNumber = p.PartNumber,
                Description = p.Description,
                UnitPrice = p.UnitPrice,
                CostPrice = p.CostPrice,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.CategoryName,
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier.SupplierName
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductDto?> GetByIdAsync(int productId, CancellationToken cancellationToken)
    {
        return await _db.Products
            .AsNoTracking()
            .Where(p => p.ProductId == productId)
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                SKU = p.SKU,
                PartNumber = p.PartNumber,
                Description = p.Description,
                UnitPrice = p.UnitPrice,
                CostPrice = p.CostPrice,
                ImageUrl = p.ImageUrl,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.CategoryName,
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier.SupplierName
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(int productId, ProductUpdateRequestDto request, CancellationToken cancellationToken)
    {
        var entity = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == productId, cancellationToken);
        if (entity is null)
            return false;

        var categoryExists = await _db.Categories
            .AsNoTracking()
            .AnyAsync(c => c.CategoryId == request.CategoryId, cancellationToken);

        if (!categoryExists)
            throw new InvalidOperationException("Category does not exist.");

        var supplierExists = await _db.Suppliers
            .AsNoTracking()
            .AnyAsync(s => s.SupplierId == request.SupplierId, cancellationToken);

        if (!supplierExists)
            throw new InvalidOperationException("Supplier does not exist.");

        entity.ProductName = request.ProductName.Trim();
        entity.SKU = request.SKU.Trim();
        entity.PartNumber = request.PartNumber.Trim();
        entity.Description = request.Description;
        entity.UnitPrice = request.UnitPrice;
        entity.CostPrice = request.CostPrice;
        entity.ImageUrl = request.ImageUrl;

        entity.CategoryId = request.CategoryId;
        entity.SupplierId = request.SupplierId;

        if (request.IsActive.HasValue)
            entity.IsActive = request.IsActive.Value;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int productId, CancellationToken cancellationToken)
    {
        var entity = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == productId, cancellationToken);
        if (entity is null)
            return false;

        _db.Products.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }
}

