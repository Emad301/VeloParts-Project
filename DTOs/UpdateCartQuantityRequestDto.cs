using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class UpdateCartQuantityRequestDto
{
    // Quantity is the final desired quantity in the cart (positive).
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

