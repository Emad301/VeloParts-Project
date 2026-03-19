using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class SupplierLinkProductsRequestDto
{
    [Required]
    public List<int> ProductIds { get; set; } = new();
}

