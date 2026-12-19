//this is a C# class which holds the values from appsetting.json file
//we creating this file mapping, Validation, Easy access

using System.ComponentModel.DataAnnotations;
namespace MyFirstApi.Settings;

public class SchoolSettings
{
    public const string SectionName = "SchoolSettings";

    [Required]
    public string SchoolName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string SupportEmail { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int MaxStudents { get; set; }

    public List<string> AllowedCourses { get; set; } = new();
}
