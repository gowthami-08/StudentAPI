
namespace MyFirstApi.Models
{
    public class CourseGrade
    {
        public int Id { get; set; }

        public string Subject { get; set; } = string.Empty;

        public int Credits { get; set; }

        public decimal GradePoint { get; set; }

        // Foreign key
        public int StudentId { get; set; }

        // Navigation property
        public Student Student { get; set; } = null!;
    }
}
