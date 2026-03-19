using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class SupplierUpdateRequestDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string SupplierName { get; set; } = null!;

    [StringLength(200)]
    public string? ContactPerson { get; set; }

    [EmailAddress]
    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(100)]
    public string? TaxNumber { get; set; }

    public bool? IsActive { get; set; }
}

