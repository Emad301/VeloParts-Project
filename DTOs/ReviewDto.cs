namespace VeloParts.DTOs;

public class ReviewDto
{
    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = null!;
    public int ProductId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; }
}

