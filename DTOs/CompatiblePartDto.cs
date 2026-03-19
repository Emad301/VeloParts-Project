namespace VeloParts.DTOs;

public class CompatiblePartDto
{
    public int CompatibilityId { get; set; }

    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string SKU { get; set; } = null!;
    public string PartNumber { get; set; } = null!;
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    public string? ImageUrl { get; set; }

    public string? Notes { get; set; }

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = null!;
}

