namespace VeloParts.Models;

public class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;
    public string SKU { get; set; } = null!;
    public string PartNumber { get; set; } = null!;
    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public ICollection<PartCompatibility> PartCompatibilities { get; set; } = new List<PartCompatibility>();

    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public ICollection<DeliveryOrderDetail> DeliveryOrderDetails { get; set; } = new List<DeliveryOrderDetail>();

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

