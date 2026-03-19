namespace VeloParts.Models;

public class Inventory
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;

    // Stock on hand for the product in the given warehouse.
    public int QuantityInStock { get; set; }
    public int ReorderLevel { get; set; }
    public int MaxStockLevel { get; set; }

    public DateTime LastUpdated { get; set; }
    public DateTime CreatedAt { get; set; }
}

