namespace VeloParts.DTOs;

public class StockTransactionDto
{
    public int TransactionId { get; set; }
    public int ProductId { get; set; }
    public string TransactionType { get; set; } = null!;
    public int Quantity { get; set; }
    public string? ReferenceId { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

