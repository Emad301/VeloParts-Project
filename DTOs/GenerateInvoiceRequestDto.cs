using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class GenerateInvoiceRequestDto
{
    // If not provided, defaults to 0 in this simplified module.
    [Range(0, 100)]
    public decimal? TaxRate { get; set; }

    [StringLength(200)]
    public string? GeneratedBy { get; set; }

    // If not provided, defaults to the order customer.
    [Range(1, int.MaxValue)]
    public int? UserId { get; set; }
}

