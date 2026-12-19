using System.ComponentModel.DataAnnotations;
namespace MyFirstApi.DTOs
{
    public class UpdateStudentDto
    {

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 to 50 Charaters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Required")]
        [EmailAddress(ErrorMessage = "Email is not Valid")]
        public string Email { get; set; } = string.Empty;

        [Range(16, 60, ErrorMessage ="Age must be between 16 and  60")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Course is required")]
        public string Course { get; set; } = string.Empty;

        public required string Phone { get; set; }

        [MinLength(1, ErrorMessage ="At least one grade point is required")]
        public List<double> Gradepoints { get; set; } = new();
    }
}
