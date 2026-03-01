using AuthCoreAPI.DTOs;
using AuthCoreAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthCoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    // POST /api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (ok, message) = await _auth.RegisterAsync(dto);
        if (!ok) return BadRequest(new { message });

        return Ok(new { message });
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (ok, message, token, email, role) = await _auth.LoginAsync(dto);
        if (!ok) return Unauthorized(new { message });

        return Ok(new { token, email, role });
    }
}