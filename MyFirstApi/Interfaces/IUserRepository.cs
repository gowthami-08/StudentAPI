//define methods for finding , checking and adding users
//Defines methods to find and update users.
using MyFirstApi.Models;

namespace MyFirstApi.Interfaces;

public interface IUserRepository
{
    Task<AppUser?> GetByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email);

    Task AddAsync(AppUser user);

    Task<AppUser?> GetByIdAsync(int id);

    Task UpdateAsync(AppUser user);
}