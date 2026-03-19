using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class CarPartCompatibilityCreateRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}

