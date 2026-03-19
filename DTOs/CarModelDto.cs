namespace VeloParts.DTOs;

public class CarModelDto
{
    public int ModelId { get; set; }

    public int BrandId { get; set; }
    public string BrandName { get; set; } = null!;
    public string? BrandLogoUrl { get; set; }

    public string ModelName { get; set; } = null!;
    public int YearStart { get; set; }
    public int YearEnd { get; set; }

    public int EngineId { get; set; }
    public string? EngineCode { get; set; }
    public string? EngineType { get; set; }
    public decimal Capacity { get; set; }
}

