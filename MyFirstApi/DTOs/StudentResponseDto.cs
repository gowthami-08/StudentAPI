
namespace MyFirstApi.DTOs;

public class StudentResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public int Age { get; set; }

    public string Course { get; set; } = string.Empty;

    public required string Phone { get; set; }

    public List<double> GradePoints { get; set; } = new();

    public double GPA { get; set; }

}
