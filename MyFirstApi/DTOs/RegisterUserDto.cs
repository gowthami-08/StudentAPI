//when a new user registers we define the input and the validations rules
using System.ComponentModel.DataAnnotations;
namespace MyFirstApi.DTOs;

public class RegisterUserDto
{
    [Required(ErrorMessage = "Full name is required")]
    [RegularExpression(
        @"^[A-Za-z]+(?:[ '-][A-Za-z]+)*$",
        ErrorMessage = "Name can contain only letters, spaces, apostrophes and hyphens")]
    [StringLength(60, MinimumLength = 3,
        ErrorMessage = "Name must be between 3 and 60 characters")]
    public string FullName { get; set; } = string.Empty;


    [Required(ErrorMessage = "Email is required")]
    [RegularExpression(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = string.Empty;


    [Required(ErrorMessage = "Password is required")]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must contain at least 8 characters, one uppercase letter, one lowercase letter, one number and one special character")]
    public string Password { get; set; } = string.Empty;


}
