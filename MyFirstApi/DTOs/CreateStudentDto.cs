using System.ComponentModel.DataAnnotations;
namespace MyFirstApi.DTO_s;

public class CreateStudentDto
{
    [Required(ErrorMessage = " Name is requires")] 
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 to 50 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email is not valid")]
    public string Email { get; set; } = string.Empty;

    [Range(16, 60, ErrorMessage = "Age must be between `16 and 60")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Course is required")]
    public string Course { get; set; } = string.Empty;

    public required string Phone { get; set; }

    [MinLength(1, ErrorMessage = "At Least one grade point is required")]
    public List<double> GradePoints { get; set; } = new();

}

