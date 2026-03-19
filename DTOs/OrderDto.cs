namespace VeloParts.DTOs;

public class OrderDto
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public string ShippingAddress { get; set; } = null!;

    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public bool IsPaid { get; set; }

    public int CustomerId { get; set; }
    public int StatusId { get; set; }
    public string StatusName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public List<OrderDetailDto> Details { get; set; } = new();
}

