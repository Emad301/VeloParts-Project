namespace VeloParts.Models;

public class Order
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
    public User Customer { get; set; } = null!;

    public int StatusId { get; set; }
    public OrderStatus Status { get; set; } = null!;

    // Field kept from ERD ("processed by") - payment processing can populate it later.
    public int? ProcessedBy { get; set; }
    public User? Processor { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}

