using Microsoft.EntityFrameworkCore;
using VeloParts.Data;
using VeloParts.DTOs;
using VeloParts.Models;

namespace VeloParts.Services;

public class InventoryService
{
    private readonly AppDbContext _db;

    public InventoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> AddWarehouseAsync(WarehouseCreateRequestDto request, CancellationToken cancellationToken)
    {
        var warehouse = new Warehouse
        {
            WarehouseName = request.WarehouseName.Trim(),
            Location = request.Location,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Warehouses.Add(warehouse);
        await _db.SaveChangesAsync(cancellationToken);
        return warehouse.WarehouseId;
    }

    public async Task<List<WarehouseDto>> GetWarehousesAsync(CancellationToken cancellationToken)
    {
        return await _db.Warehouses
            .AsNoTracking()
            .OrderBy(w => w.WarehouseName)
            .Select(w => new WarehouseDto
            {
                WarehouseId = w.WarehouseId,
                WarehouseName = w.WarehouseName,
                Location = w.Location,
                IsActive = w.IsActive,
                CreatedAt = w.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<InventoryDto>> GetInventoriesAsync(CancellationToken cancellationToken)
    {
        return await _db.Inventories
            .AsNoTracking()
            .OrderBy(i => i.WarehouseId)
            .ThenBy(i => i.ProductId)
            .Select(i => new InventoryDto
            {
                InventoryId = i.InventoryId,
                ProductId = i.ProductId,
                ProductName = i.Product.ProductName,
                WarehouseId = i.WarehouseId,
                WarehouseName = i.Warehouse.WarehouseName,
                QuantityInStock = i.QuantityInStock,
                ReorderLevel = i.ReorderLevel,
                MaxStockLevel = i.MaxStockLevel,
                LastUpdated = i.LastUpdated,
                CreatedAt = i.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<InventoryDto?> GetInventoryAsync(int productId, int warehouseId, CancellationToken cancellationToken)
    {
        return await _db.Inventories
            .AsNoTracking()
            .Where(i => i.ProductId == productId && i.WarehouseId == warehouseId)
            .Select(i => new InventoryDto
            {
                InventoryId = i.InventoryId,
                ProductId = i.ProductId,
                ProductName = i.Product.ProductName,
                WarehouseId = i.WarehouseId,
                WarehouseName = i.Warehouse.WarehouseName,
                QuantityInStock = i.QuantityInStock,
                ReorderLevel = i.ReorderLevel,
                MaxStockLevel = i.MaxStockLevel,
                LastUpdated = i.LastUpdated,
                CreatedAt = i.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<InventoryAdjustmentResponseDto> AdjustStockAsync(
        InventoryAdjustmentRequestDto request,
        CancellationToken cancellationToken)
    {
        var transactionType = request.TransactionType.Trim().ToUpperInvariant();
        var isIncrease = transactionType == "INCREASE";
        var isDecrease = transactionType == "DECREASE";

        if (!isIncrease && !isDecrease)
            throw new InvalidOperationException("TransactionType must be either INCREASE or DECREASE.");

        if (request.Quantity <= 0)
            throw new InvalidOperationException("Quantity must be a positive integer.");

        // Do everything in one DB transaction so we always keep:
        // inventory quantity and the stock transaction log in sync.
        await using var dbTransaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        // Validate referenced entities first.
        var productExists = await _db.Products.AnyAsync(p => p.ProductId == request.ProductId, cancellationToken);
        if (!productExists)
            throw new InvalidOperationException("Product does not exist.");

        var warehouseExists = await _db.Warehouses.AnyAsync(w => w.WarehouseId == request.WarehouseId, cancellationToken);
        if (!warehouseExists)
            throw new InvalidOperationException("Warehouse does not exist.");

        var inventory = await _db.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == request.ProductId && i.WarehouseId == request.WarehouseId, cancellationToken);

        int delta = isIncrease ? request.Quantity : -request.Quantity;

        if (inventory is null)
        {
            if (delta < 0)
                throw new InvalidOperationException("Cannot decrease stock when inventory record does not exist.");

            inventory = new Inventory
            {
                ProductId = request.ProductId,
                WarehouseId = request.WarehouseId,
                QuantityInStock = delta,
                ReorderLevel = 0,
                MaxStockLevel = 0,
                LastUpdated = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _db.Inventories.Add(inventory);
        }
        else
        {
            // Handle stock changes carefully: never allow negative inventory.
            if (delta < 0 && inventory.QuantityInStock < request.Quantity)
                throw new InvalidOperationException("Insufficient stock for this DECREASE transaction.");

            inventory.QuantityInStock += delta;
            inventory.LastUpdated = DateTime.UtcNow;
        }

        var stockTransaction = new StockTransaction
        {
            ProductId = request.ProductId,
            TransactionType = transactionType,
            Quantity = request.Quantity, // magnitude
            ReferenceId = request.ReferenceId,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow,
            // CreatedBy/UserId intentionally left null for now.
        };

        _db.StockTransactions.Add(stockTransaction);

        await _db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);

        // Fetch the updated inventory projection to return.
        var updated = await GetInventoryAsync(request.ProductId, request.WarehouseId, cancellationToken);
        if (updated is null)
            throw new InvalidOperationException("Inventory update succeeded but inventory row was not found.");

        return new InventoryAdjustmentResponseDto
        {
            Inventory = updated,
            TransactionId = stockTransaction.TransactionId
        };
    }
}

