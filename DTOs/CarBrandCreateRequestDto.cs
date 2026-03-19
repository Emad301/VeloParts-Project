using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class CarBrandCreateRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string BrandName { get; set; } = null!;

    [StringLength(100)]
    public string? Country { get; set; }

    [Url]
    [StringLength(500)]
    public string? LogoUrl { get; set; }
}

