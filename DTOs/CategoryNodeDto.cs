namespace VeloParts.DTOs;

public class CategoryNodeDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int? ParentCategoryId { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<CategoryNodeDto> Children { get; set; } = new();
}

