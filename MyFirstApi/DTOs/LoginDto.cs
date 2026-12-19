//For an existing user we define what input and validations should be there
using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "Email is required")]
    [RegularExpression(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = string.Empty;


    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must contain at least 8 characters")]
    public string Password { get; set; } = string.Empty;
}
