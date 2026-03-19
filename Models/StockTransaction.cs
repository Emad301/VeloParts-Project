namespace VeloParts.Models;

public class StockTransaction
{
    public int TransactionId { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string TransactionType { get; set; } = null!;

    // Quantity is stored as a positive magnitude; inventory change is derived from TransactionType.
    public int Quantity { get; set; }

    public string? ReferenceId { get; set; }
    public string? Notes { get; set; }

    public int? CreatedBy { get; set; }
    public int? UserId { get; set; }

    public DateTime CreatedAt { get; set; }
}

