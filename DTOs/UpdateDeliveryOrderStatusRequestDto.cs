using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class UpdateDeliveryOrderStatusRequestDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Status { get; set; } = null!;
}

