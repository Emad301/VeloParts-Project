namespace VeloParts.DTOs;

public class DeliveryOrderDto
{
    public int DeliveryOrderId { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public List<DeliveryOrderDetailDto> Details { get; set; } = new();
}

