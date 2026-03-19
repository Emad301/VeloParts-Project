using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class CategoryCreateRequestDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string CategoryName { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    // When null, the category is considered a root category.
    public int? ParentCategoryId { get; set; }
}

