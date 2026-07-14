using Microsoft.AspNetCore.Mvc;
using SupplyChain.Application.DTOs;
using SupplyChain.Application.Interfaces;

namespace SupplyChain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("login")]
    public async Task<ActionResult<AuthDto>> Login([FromBody] LoginRequest request)
    {
        var result = await _auth.LoginAsync(request.Username, request.Password);
        return result is null ? Unauthorized(new { message = "Invalid credentials" }) : Ok(result);
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthDto>> Register([FromBody] RegisterRequest request)
    {
        var result = await _auth.RegisterAsync(request.Username, request.Email, request.Password, request.Role);
        return Ok(result);
    }
}

public record LoginRequest(string Username, string Password);
public record RegisterRequest(string Username, string Email, string Password, string Role = "Viewer");
