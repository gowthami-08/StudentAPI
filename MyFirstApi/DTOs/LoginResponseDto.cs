//after logging in the server will response with these responses
namespace MyFirstApi.DTOs;

public class LoginResponseDto
{
    public string Message { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
