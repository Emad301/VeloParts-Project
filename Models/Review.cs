namespace VeloParts.Models;

public class Review
{
    public int ReviewId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Rating { get; set; }
    public string? Comment { get; set; }

    public bool IsVerified { get; set; } = false;

    public DateTime CreatedAt { get; set; }
}

