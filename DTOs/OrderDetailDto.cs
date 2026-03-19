namespace VeloParts.DTOs;

public class OrderDetailDto
{
    public int OrderDetailId { get; set; }

    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;

    public string SKU { get; set; } = null!;
    public string PartNumber { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal LineTotal { get; set; }
}

