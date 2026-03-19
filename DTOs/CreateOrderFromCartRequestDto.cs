using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class CreateOrderFromCartRequestDto
{
    [Required]
    [StringLength(1000, MinimumLength = 5)]
    public string ShippingAddress { get; set; } = null!;
}

