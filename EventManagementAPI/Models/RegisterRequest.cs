using System.ComponentModel.DataAnnotations;

namespace EventManagementAPI.Models;

public class RegisterRequest
{
    [Required]
    public string Username { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = null!;

    public string RoleName { get; set; } = "User";
}
