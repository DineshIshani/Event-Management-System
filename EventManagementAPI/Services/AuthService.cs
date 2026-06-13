using EventManagementAPI.Models;
using EventManagementAPI.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace EventManagementAPI.Services;

public interface IAuthService
{
    Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request);
    Task<(bool Success, string Token, User? User, string Message)> LoginAsync(LoginRequest request);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IJwtTokenService _tokenService;

    public AuthService(IUserRepository userRepository, IRoleRepository roleRepository, IJwtTokenService tokenService)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _tokenService = tokenService;
    }

    public async Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepository.UserExistsAsync(request.Username, request.Email))
            return (false, "Username or Email already exists");

        var role = await _roleRepository.GetRoleByNameAsync(request.RoleName) 
            ?? await _roleRepository.GetRoleByNameAsync("User");

        if (role == null)
            return (false, "Role not found");

        var passwordHash = HashPassword(request.Password);
        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            RoleId = role.Id
        };

        await _userRepository.CreateUserAsync(user);
        return (true, "User registered successfully");
    }

    public async Task<(bool Success, string Token, User? User, string Message)> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetUserByUsernameAsync(request.Username);
        if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
            return (false, "", null, "Invalid username or password");

        var token = _tokenService.GenerateToken(user);
        return (true, token, user, "Login successful");
    }

    private static string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    private static bool VerifyPassword(string password, string hash)
    {
        var hashOfInput = HashPassword(password);
        return hashOfInput == hash;
    }
}
