using System.ComponentModel.DataAnnotations;

namespace AuthCoreAPI.Models;

public class User
{
    [Key]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "User";
}