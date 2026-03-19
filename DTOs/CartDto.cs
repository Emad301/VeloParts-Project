namespace VeloParts.DTOs;

public class CartDto
{
    public int CartId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<CartItemDto> Items { get; set; } = new();
    public int TotalQuantity { get; set; }
}

