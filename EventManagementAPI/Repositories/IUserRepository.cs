using EventManagementAPI.Models;

namespace EventManagementAPI.Repositories;

public interface IUserRepository
{
    Task<User?> GetUserByUsernameAsync(string username);
    Task<User?> GetUserByIdAsync(int id);
    Task<User> CreateUserAsync(User user);
    Task<bool> UserExistsAsync(string username, string email);
    Task SaveChangesAsync();
}
