using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class DeliveryOrderCreateRequestDto
{
    // If not provided, defaults to current UTC time.
    public DateTime? OrderDate { get; set; }

    // If not provided, defaults to "Pending".
    [StringLength(50)]
    public string? Status { get; set; }

    [Required]
    [MinLength(1)]
    public List<DeliveryOrderDetailCreateRequestDto> Details { get; set; } = new();
}

