namespace VeloParts.DTOs;

public class DeliveryOrderDetailDto
{
    public int DeliveryOrderDetailId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string SKU { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public DateTime CreatedAt { get; set; }
}

