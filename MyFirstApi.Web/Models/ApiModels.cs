using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MyFirstApi.Web.Models;

public class SchoolInfoResponse
{
    public string Environment { get; set; } = string.Empty;
    public string? ViaIndexer { get; set; }
    public int ViaGetValue { get; set; }
    public SchoolOptionsDto ViaOptions { get; set; } = new();
}

public class SchoolOptionsDto
{
    public string SchoolName { get; set; } = string.Empty;
    public string SupportEmail { get; set; } = string.Empty;
    public int MaxStudents { get; set; }
    public List<string> AllowedCourses { get; set; } = new();
}

public class LoginRequest
{
    [Required(ErrorMessage = "Email is required.")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must contain at least 8 characters.")]
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    [Required(ErrorMessage = "Full name is required.")]
    [RegularExpression(@"^[A-Za-z]+(?:[ '-][A-Za-z]+)*$", ErrorMessage = "Name can contain only letters, spaces, apostrophes, and hyphens.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 60 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must be 8+ chars with uppercase, lowercase, number, and special character (@$!%*?&).")]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Message { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class StudentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Course { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public List<double> GradePoints { get; set; } = new();
    public double GPA { get; set; }
}

public class StudentFormModel
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 to 50 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Range(16, 60, ErrorMessage = "Age must be between 16 and 60.")]
    public int Age { get; set; } = 18;

    [Required(ErrorMessage = "Course is required.")]
    public string Course { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    public string Phone { get; set; } = string.Empty;

    [Range(0.0, 4.0, ErrorMessage = "Initial grade point must be between 0.0 and 4.0.")]
    public double InitialGradePoint { get; set; } = 3.5;
}

public class CreateStudentPayload
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Course { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public List<double> GradePoints { get; set; } = new();
}

public class UpdateStudentPayload
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Course { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    [JsonPropertyName("gradepoints")]
    public List<double> Gradepoints { get; set; } = new();
}

public class AddGradeRequest
{
    [Required(ErrorMessage = "Subject is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Subject must be 2 to 50 characters.")]
    public string Subject { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10.")]
    public int Credits { get; set; } = 3;

    [Range(0.0, 4.0, ErrorMessage = "Grade point must be between 0.0 and 4.0.")]
    public decimal GradePoint { get; set; } = 3.5m;
}

public class GpaResponse
{
    public int StudentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int GradeCount { get; set; }
    public int TotalCredits { get; set; }
    public decimal? Gpa { get; set; }
}

public class ChangeUserRoleRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "User ID must be greater than 0.")]
    public int UserId { get; set; } = 1;

    [Required(ErrorMessage = "Role is required.")]
    public string Role { get; set; } = "User";
}

public class ApiResult<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? ErrorMessage { get; init; }
    public int StatusCode { get; init; }

    public static ApiResult<T> Ok(T data, int statusCode = 200) =>
        new() { Success = true, Data = data, StatusCode = statusCode };

    public static ApiResult<T> Fail(string message, int statusCode) =>
        new() { Success = false, ErrorMessage = message, StatusCode = statusCode };
}
