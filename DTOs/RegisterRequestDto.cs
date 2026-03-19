using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class RegisterRequestDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Username { get; set; } = null!;

    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = null!;

    [Required]
    [StringLength(200, MinimumLength = 8)]
    public string Password { get; set; } = null!;

    // Optional: if not provided, the service assigns the default `User` role.
    [StringLength(100)]
    public string? RoleName { get; set; }
}

