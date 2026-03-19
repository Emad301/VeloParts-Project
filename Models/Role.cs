namespace VeloParts.Models;

public class Role
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

