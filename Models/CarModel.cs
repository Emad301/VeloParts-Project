namespace VeloParts.Models;

public class CarModel
{
    public int ModelId { get; set; }

    public int BrandId { get; set; }
    public CarBrand Brand { get; set; } = null!;

    public string ModelName { get; set; } = null!;
    public int YearStart { get; set; }
    public int YearEnd { get; set; }

    public int EngineId { get; set; }
    public Engine Engine { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public ICollection<PartCompatibility> PartCompatibilities { get; set; } = new List<PartCompatibility>();
}

