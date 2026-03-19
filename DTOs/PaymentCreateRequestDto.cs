using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class PaymentCreateRequestDto
{
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    // Exactly one of PaymentMethodId / PaymentMethodName should be provided.
    [Range(1, int.MaxValue)]
    public int? PaymentMethodId { get; set; }

    [StringLength(100, MinimumLength = 2)]
    public string? PaymentMethodName { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [StringLength(200)]
    public string? TransactionRef { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public DateTime? PaymentDate { get; set; }
}

