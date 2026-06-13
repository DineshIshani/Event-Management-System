using EventManagementAPI.Models;

namespace EventManagementAPI.Repositories;

public interface IRoleRepository
{
    Task<Role?> GetRoleByNameAsync(string name);
    Task<Role?> GetRoleByIdAsync(int id);
    Task<IEnumerable<Role>> GetAllRolesAsync();
}
