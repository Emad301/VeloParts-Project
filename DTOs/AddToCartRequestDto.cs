using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class AddToCartRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    // Quantity is always a positive magnitude.
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

