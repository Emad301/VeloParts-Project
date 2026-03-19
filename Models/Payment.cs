namespace VeloParts.Models;

public class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public int PaymentMethodId { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? TransactionRef { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
}

