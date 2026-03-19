namespace VeloParts.Models;

public class CarBrand
{
    public int BrandId { get; set; }

    public string BrandName { get; set; } = null!;
    public string? Country { get; set; }
    public string? LogoUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<CarModel> Models { get; set; } = new List<CarModel>();
}

