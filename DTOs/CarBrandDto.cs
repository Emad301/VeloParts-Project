namespace VeloParts.DTOs;

public class CarBrandDto
{
    public int BrandId { get; set; }
    public string BrandName { get; set; } = null!;
    public string? Country { get; set; }
    public string? LogoUrl { get; set; }
}

