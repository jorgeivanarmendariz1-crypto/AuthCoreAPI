using System.ComponentModel.DataAnnotations;

namespace AuthCoreAPI.DTOs;

public class RegisterDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    // Si no lo mandamos, será "User"
    public string? Role { get; set; }
}