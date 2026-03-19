namespace VeloParts.DTOs;

public class WarehouseDto
{
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = null!;
    public string? Location { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

