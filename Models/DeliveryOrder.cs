namespace VeloParts.Models;

public class DeliveryOrder
{
    public int DeliveryOrderId { get; set; }

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public ICollection<DeliveryOrderDetail> Details { get; set; } = new List<DeliveryOrderDetail>();
}

