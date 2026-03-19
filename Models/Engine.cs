namespace VeloParts.Models;

public class Engine
{
    public int EngineId { get; set; }

    public string EngineCode { get; set; } = null!;
    public string? EngineType { get; set; }
    public decimal Capacity { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<CarModel> CarModels { get; set; } = new List<CarModel>();
}

