namespace VeloParts.Models;

public class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;

    // Stored as: {iterations}.{salt}.{hash}
    public string PasswordHash { get; set; } = null!;

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<Cart> Carts { get; set; } = new List<Cart>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

