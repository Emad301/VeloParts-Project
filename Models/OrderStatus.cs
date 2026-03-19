namespace VeloParts.Models;

public class OrderStatus
{
    public int StatusId { get; set; }
    public string StatusName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

