namespace MyFirstApi.DTOs;

public class GpaResponseDto
{
    public int StudentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int GradeCount { get; set; }
    public int TotalCredits { get; set; }

    public decimal? Gpa {  get; set; }
}
