namespace VeloParts.Models;

public class Invoice
{
    public int InvoiceId { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public string InvoiceNumber { get; set; } = null!;

    public DateTime InvoiceDate { get; set; }

    public decimal TaxRate { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public bool IsPaid { get; set; }

    public string GeneratedBy { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}

