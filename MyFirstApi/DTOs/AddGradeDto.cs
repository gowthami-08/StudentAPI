using System.ComponentModel.DataAnnotations;
namespace MyFirstApi.DTOs;

public class AddGradeDto
{
    [Required(ErrorMessage = "Suject is Required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Subject must be 2 to 50 Characters")]
    public string Subject { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10")]
    public int Credits { get; set; }

    [Range(0.0, 4.0, ErrorMessage = "Frade point must be Betweeen 0.0 and 4.0")]
    public decimal GradePoint { get; set; }
}

