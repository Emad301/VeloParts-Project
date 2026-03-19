using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class CarModelCreateRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int BrandId { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string ModelName { get; set; } = null!;

    [Required]
    [Range(1900, 3000)]
    public int YearStart { get; set; }

    [Required]
    [Range(1900, 3000)]
    public int YearEnd { get; set; }

    // Create engine inline as part of the car model creation.
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string EngineCode { get; set; } = null!;

    [StringLength(100)]
    public string? EngineType { get; set; }

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Capacity { get; set; }
}

