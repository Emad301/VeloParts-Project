namespace VeloParts.DTOs;

public class InventoryAdjustmentResponseDto
{
    public InventoryDto Inventory { get; set; } = null!;
    public int TransactionId { get; set; }
}

