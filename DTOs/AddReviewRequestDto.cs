using System.ComponentModel.DataAnnotations;

namespace VeloParts.DTOs;

public class AddReviewRequestDto
{
    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(2000)]
    public string? Comment { get; set; }
}

