using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class WarehouseCreateRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string WarehouseName { get; set; } = null!;

    [StringLength(500)]
    public string? Location { get; set; }
}

