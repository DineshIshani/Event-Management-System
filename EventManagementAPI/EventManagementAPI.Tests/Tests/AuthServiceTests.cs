using EventManagementAPI.Models;
using EventManagementAPI.Repositories;
using EventManagementAPI.Services;
using Moq;
using NUnit.Framework;

namespace EventManagementAPI.Tests;

[TestFixture]
public class AuthServiceTests
{
    private Mock<IUserRepository> _userRepository = null!;
    private Mock<IRoleRepository> _roleRepository = null!;
    private Mock<IJwtTokenService> _tokenService = null!;
    private AuthService _authService = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepository = new Mock<IUserRepository>();
        _roleRepository = new Mock<IRoleRepository>();
        _tokenService = new Mock<IJwtTokenService>();
        _authService = new AuthService(_userRepository.Object, _roleRepository.Object, _tokenService.Object);
    }

    [Test]
    public async Task RegisterAsync_ReturnsSuccess_WhenUserDoesNotExistAndRoleFound()
    {
        var request = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "Password1!",
            RoleName = "User"
        };

        _userRepository.Setup(x => x.UserExistsAsync(request.Username, request.Email)).ReturnsAsync(false);
        _roleRepository.Setup(x => x.GetRoleByNameAsync(request.RoleName)).ReturnsAsync(new Role { Id = 2, Name = "User" });
        _userRepository.Setup(x => x.CreateUserAsync(It.IsAny<User>())).ReturnsAsync((User user) => user);

        var result = await _authService.RegisterAsync(request);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Message, Is.EqualTo("User registered successfully"));
        _userRepository.Verify(x => x.CreateUserAsync(It.Is<User>(u => u.Username == request.Username && u.Email == request.Email && !string.IsNullOrEmpty(u.PasswordHash) && u.RoleId == 2)), Times.Once);
    }

    [Test]
    public async Task RegisterAsync_ReturnsFailure_WhenUserAlreadyExists()
    {
        var request = new RegisterRequest { Username = "existing", Email = "existing@example.com", Password = "Password1!" };

        _userRepository.Setup(x => x.UserExistsAsync(request.Username, request.Email)).ReturnsAsync(true);

        var result = await _authService.RegisterAsync(request);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Is.EqualTo("Username or Email already exists"));
        _userRepository.Verify(x => x.CreateUserAsync(It.IsAny<User>()), Times.Never);
    }

    [Test]
    public async Task LoginAsync_ReturnsSuccess_WhenCredentialsAreValid()
    {
        var request = new LoginRequest { Username = "loginuser", Password = "Password1!" };
        var storedUser = new User { Id = 5, Username = request.Username, Email = "login@example.com", PasswordHash = Convert.ToBase64String(System.Security.Cryptography.SHA256.Create().ComputeHash(System.Text.Encoding.UTF8.GetBytes(request.Password))), Role = new Role { Id = 1, Name = "User" } };

        _userRepository.Setup(x => x.GetUserByUsernameAsync(request.Username)).ReturnsAsync(storedUser);
        _tokenService.Setup(x => x.GenerateToken(storedUser)).Returns("token-value");

        var result = await _authService.LoginAsync(request);

        Assert.That(result.Success, Is.True);
        Assert.That(result.Token, Is.EqualTo("token-value"));
        Assert.That(result.User, Is.SameAs(storedUser));
        Assert.That(result.Message, Is.EqualTo("Login successful"));
    }

    [Test]
    public async Task LoginAsync_ReturnsFailure_WhenPasswordIsInvalid()
    {
        var request = new LoginRequest { Username = "user1", Password = "WrongPass" };
        var storedUser = new User { Id = 7, Username = request.Username, Email = "user1@example.com", PasswordHash = Convert.ToBase64String(System.Security.Cryptography.SHA256.Create().ComputeHash(System.Text.Encoding.UTF8.GetBytes("CorrectPass"))), Role = new Role { Id = 1, Name = "User" } };

        _userRepository.Setup(x => x.GetUserByUsernameAsync(request.Username)).ReturnsAsync(storedUser);

        var result = await _authService.LoginAsync(request);

        Assert.That(result.Success, Is.False);
        Assert.That(result.Token, Is.Empty);
        Assert.That(result.User, Is.Null);
        Assert.That(result.Message, Is.EqualTo("Invalid username or password"));
    }
}
