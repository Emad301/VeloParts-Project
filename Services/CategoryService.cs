using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class CategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> AddAsync(CategoryCreateRequestDto request, CancellationToken cancellationToken)
    {
        int? parentId = request.ParentCategoryId;

        if (parentId.HasValue && parentId.Value <= 0)
            throw new InvalidOperationException("ParentCategoryId must be a positive integer.");

        if (parentId.HasValue)
        {
            var parentExists = await _db.Categories
                .AnyAsync(c => c.CategoryId == parentId.Value, cancellationToken);
            if (!parentExists)
                throw new InvalidOperationException("Parent category does not exist.");
        }

        var entity = new Category
        {
            CategoryName = request.CategoryName.Trim(),
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            ParentCategoryId = parentId,
            CreatedAt = DateTime.UtcNow
        };

        _db.Categories.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return entity.CategoryId;
    }

    public async Task<List<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.ParentCategoryId)
            .ThenBy(c => c.CategoryName)
            .ToListAsync(cancellationToken);

        return categories.Select(ToDto).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int categoryId, CancellationToken cancellationToken)
    {
        var category = await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId, cancellationToken);

        return category is null ? null : ToDto(category);
    }

    public async Task<bool> UpdateAsync(int categoryId, CategoryUpdateRequestDto request, CancellationToken cancellationToken)
    {
        var entity = await _db.Categories
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId, cancellationToken);

        if (entity is null)
            return false;

        if (request.ParentCategoryId.HasValue && request.ParentCategoryId.Value == categoryId)
            throw new InvalidOperationException("A category cannot be its own parent.");

        if (request.ParentCategoryId.HasValue)
        {
            var parentExists = await _db.Categories
                .AnyAsync(c => c.CategoryId == request.ParentCategoryId.Value, cancellationToken);
            if (!parentExists)
                throw new InvalidOperationException("Parent category does not exist.");
        }

        entity.CategoryName = request.CategoryName.Trim();
        entity.Description = request.Description;
        entity.ImageUrl = request.ImageUrl;
        entity.ParentCategoryId = request.ParentCategoryId;

        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int categoryId, CancellationToken cancellationToken)
    {
        var entity = await _db.Categories
            .Include(c => c.Children)
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId, cancellationToken);

        if (entity is null)
            return false;

        // Keep it simple: prevent deleting categories that still have children.
        if (entity.Children.Any())
            throw new InvalidOperationException("Cannot delete a category that has child categories.");

        _db.Categories.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<List<CategoryNodeDto>> GetNestedAsync(CancellationToken cancellationToken)
    {
        // Load everything then build the tree in memory.
        var categories = await _db.Categories
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        // Build a parentId -> children lookup for fast tree construction.
        // EF uses `null` for root categories; `Dictionary` keys are non-nullable, so we use sentinel `0`.
        var childrenByParent = new Dictionary<int, List<Category>>();
        foreach (var c in categories)
        {
            var key = c.ParentCategoryId ?? 0;
            if (!childrenByParent.TryGetValue(key, out var list))
            {
                list = new List<Category>();
                childrenByParent[key] = list;
            }
            list.Add(c);
        }

        List<CategoryNodeDto> BuildTree(int? parentId)
        {
            var key = parentId ?? 0;

            if (!childrenByParent.TryGetValue(key, out var children))
                return new List<CategoryNodeDto>();

            return children
                .OrderBy(c => c.CategoryName)
                .Select(child => new CategoryNodeDto
                {
                    CategoryId = child.CategoryId,
                    CategoryName = child.CategoryName,
                    Description = child.Description,
                    ImageUrl = child.ImageUrl,
                    ParentCategoryId = child.ParentCategoryId,
                    CreatedAt = child.CreatedAt,
                    Children = BuildTree(child.CategoryId)
                })
                .ToList();
        }

        // Root nodes are those with ParentCategoryId == null.
        return BuildTree(null);
    }

    private static CategoryDto ToDto(Category c) =>
        new()
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName,
            Description = c.Description,
            ImageUrl = c.ImageUrl,
            ParentCategoryId = c.ParentCategoryId,
            CreatedAt = c.CreatedAt
        };
}

