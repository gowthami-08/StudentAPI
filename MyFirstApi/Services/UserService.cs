//Validates the role and handles role-changing logic.
using MyFirstApi.Constants;
using MyFirstApi.Interfaces;

namespace MyFirstApi.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> ChangeRoleAsync(int userId, string role)
    {
        var allowedRoles = new[]
        {
            UserRoles.Admin,
            UserRoles.Teacher,
            UserRoles.Student,
            UserRoles.User
        };

        if (!allowedRoles.Contains(role))
        {
            throw new ArgumentException("Invalid role.");
        }

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            return false;
        }

        user.Role = role;

        await _userRepository.UpdateAsync(user);

        return true;
    }
}