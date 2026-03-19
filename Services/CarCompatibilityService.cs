using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class CarCompatibilityService
{
    private readonly AppDbContext _db;

    public CarCompatibilityService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> AddBrandAsync(CarBrandCreateRequestDto request, CancellationToken cancellationToken)
    {
        var brand = new CarBrand
        {
            BrandName = request.BrandName.Trim(),
            Country = request.Country,
            LogoUrl = request.LogoUrl,
            CreatedAt = DateTime.UtcNow
        };

        _db.CarBrands.Add(brand);
        await _db.SaveChangesAsync(cancellationToken);

        return brand.BrandId;
    }

    public async Task<int> AddModelAsync(CarModelCreateRequestDto request, CancellationToken cancellationToken)
    {
        var brandExists = await _db.CarBrands
            .AsNoTracking()
            .AnyAsync(b => b.BrandId == request.BrandId, cancellationToken);

        if (!brandExists)
            throw new InvalidOperationException("Car brand does not exist.");

        if (request.YearStart > request.YearEnd)
            throw new InvalidOperationException("YearStart cannot be greater than YearEnd.");

        // Create engine inline (simple relationship-first approach).
        var engine = new Engine
        {
            EngineCode = request.EngineCode.Trim(),
            EngineType = request.EngineType,
            Capacity = request.Capacity,
            CreatedAt = DateTime.UtcNow
        };

        _db.Engines.Add(engine);
        await _db.SaveChangesAsync(cancellationToken);

        var model = new CarModel
        {
            BrandId = request.BrandId,
            EngineId = engine.EngineId,
            ModelName = request.ModelName.Trim(),
            YearStart = request.YearStart,
            YearEnd = request.YearEnd,
            CreatedAt = DateTime.UtcNow
        };

        _db.CarModels.Add(model);
        await _db.SaveChangesAsync(cancellationToken);

        return model.ModelId;
    }

    public async Task<int> LinkProductToModelAsync(
        int modelId,
        CarPartCompatibilityCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        var modelExists = await _db.CarModels
            .AsNoTracking()
            .AnyAsync(m => m.ModelId == modelId, cancellationToken);

        if (!modelExists)
            throw new InvalidOperationException("Car model does not exist.");

        var productExists = await _db.Products
            .AsNoTracking()
            .AnyAsync(p => p.ProductId == request.ProductId, cancellationToken);

        if (!productExists)
            throw new InvalidOperationException("Product does not exist.");

        var existing = await _db.PartCompatibilities
            .AsNoTracking()
            .FirstOrDefaultAsync(
                pc => pc.ModelId == modelId && pc.ProductId == request.ProductId,
                cancellationToken);

        if (existing is not null)
            return existing.CompatibilityId;

        var compatibility = new PartCompatibility
        {
            ProductId = request.ProductId,
            ModelId = modelId,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _db.PartCompatibilities.Add(compatibility);
        await _db.SaveChangesAsync(cancellationToken);

        return compatibility.CompatibilityId;
    }

    public async Task<List<CompatiblePartDto>> GetCompatiblePartsAsync(int modelId, CancellationToken cancellationToken)
    {
        return await _db.PartCompatibilities
            .AsNoTracking()
            .Where(pc => pc.ModelId == modelId)
            .Select(pc => new CompatiblePartDto
            {
                CompatibilityId = pc.CompatibilityId,
                ProductId = pc.ProductId,
                ProductName = pc.Product.ProductName,
                SKU = pc.Product.SKU,
                PartNumber = pc.Product.PartNumber,
                Description = pc.Product.Description,
                UnitPrice = pc.Product.UnitPrice,
                ImageUrl = pc.Product.ImageUrl,
                Notes = pc.Notes,
                CategoryId = pc.Product.CategoryId,
                CategoryName = pc.Product.Category.CategoryName,
                SupplierId = pc.Product.SupplierId,
                SupplierName = pc.Product.Supplier.SupplierName
            })
            .OrderBy(x => x.ProductName)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<CarBrandDto>> GetCarBrandsAsync(CancellationToken cancellationToken)
    {
        return await _db.CarBrands
            .AsNoTracking()
            .OrderBy(b => b.BrandName)
            .Select(b => new CarBrandDto
            {
                BrandId = b.BrandId,
                BrandName = b.BrandName,
                Country = b.Country,
                LogoUrl = b.LogoUrl
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<CarModelDto>> GetCarModelsByBrandAsync(int brandId, CancellationToken cancellationToken)
    {
        return await _db.CarModels
            .AsNoTracking()
            .Where(m => m.BrandId == brandId)
            .Select(m => new CarModelDto
            {
                ModelId = m.ModelId,
                BrandId = m.BrandId,
                BrandName = m.Brand.BrandName,
                BrandLogoUrl = m.Brand.LogoUrl,
                ModelName = m.ModelName,
                YearStart = m.YearStart,
                YearEnd = m.YearEnd,
                EngineId = m.EngineId,
                EngineCode = m.Engine.EngineCode,
                EngineType = m.Engine.EngineType,
                Capacity = m.Engine.Capacity
            })
            .OrderBy(m => m.ModelName)
            .ToListAsync(cancellationToken);
    }
}

