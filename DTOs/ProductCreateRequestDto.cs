using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class ProductCreateRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string ProductName { get; set; } = null!;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string SKU { get; set; } = null!;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string PartNumber { get; set; } = null!;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CostPrice { get; set; }

    // Optional image URL. If provided, must be a valid absolute URL.
    [Url]
    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }
}

