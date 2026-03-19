namespace VeloParts.Models;

public class PartCompatibility
{
    public int CompatibilityId { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int ModelId { get; set; }
    public CarModel CarModel { get; set; } = null!;

    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

