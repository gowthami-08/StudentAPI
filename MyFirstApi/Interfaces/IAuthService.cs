
//defied the registration and login service method
using MyFirstApi.DTOs;
namespace MyFirstApi.Interfaces;
public interface IAuthService
{
    Task<bool> RegisterAsync(RegisterUserDto dto);
    Task<LoginResponseDto?> LoginAsync(LoginDto dto);
}
 