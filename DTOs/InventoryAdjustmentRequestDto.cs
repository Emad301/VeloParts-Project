using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class InventoryAdjustmentRequestDto
{
    // For safety, quantity is always treated as a positive magnitude.
    // Use `TransactionType` to indicate increase/decrease.
    [Required]
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int WarehouseId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    // Allowed: INCREASE, DECREASE
    [Required]
    [StringLength(20, MinimumLength = 3)]
    public string TransactionType { get; set; } = null!;

    [StringLength(200)]
    public string? ReferenceId { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}

