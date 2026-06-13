namespace EventManagementAPI.Models;

public class UserResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string RoleName { get; set; } = null!;

    public static UserResponse FromUser(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            RoleName = user.Role?.Name ?? string.Empty
        };
    }
}
