namespace VeloParts.Models;

public class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    // Self-referencing FK for nested categories.
    public int? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();

    public ICollection<Category> Children { get; set; } = new List<Category>();
}

