namespace VeloParts.Models;

public class Warehouse
{
    public int WarehouseId { get; set; }

    public string WarehouseName { get; set; } = null!;
    public string? Location { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
}

