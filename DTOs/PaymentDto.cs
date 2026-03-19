namespace VeloParts.DTOs;

public class PaymentDto
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }

    public int PaymentMethodId { get; set; }
    public string PaymentMethodName { get; set; } = null!;

    public string Status { get; set; } = null!;
    public string? TransactionRef { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

