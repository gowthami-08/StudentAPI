namespace MyFirstApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Course { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public string InternalRemarks { get; set; } = string.Empty;

        public required string Phone { get; set; }

         public List<CourseGrade> Grades { get; set; } = new();

    }
}
