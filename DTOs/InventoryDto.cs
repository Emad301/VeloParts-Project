namespace VeloParts.DTOs;

public class InventoryDto
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;

    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = null!;

    public int QuantityInStock { get; set; }
    public int ReorderLevel { get; set; }
    public int MaxStockLevel { get; set; }

    public DateTime LastUpdated { get; set; }
    public DateTime CreatedAt { get; set; }
}

