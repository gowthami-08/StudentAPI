//defines the role changing service method
namespace MyFirstApi.Interfaces;


public interface IUserService
{
    public  Task<bool> ChangeRoleAsync(int userId, string role);
}
