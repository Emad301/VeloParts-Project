namespace VeloParts.Models;

public class DeliveryOrderDetail
{
    public int DeliveryOrderDetailId { get; set; }

    public int DeliveryOrderId { get; set; }
    public DeliveryOrder DeliveryOrder { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }

    public DateTime CreatedAt { get; set; }
}

