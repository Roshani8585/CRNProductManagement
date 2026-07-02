using Asp.Versioning;
using CRNProductManagement.Application.DTOs.Auth;
using CRNProductManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRNProductManagement.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Register a new user.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);

        return Ok(result);
    }
    /// <summary>
    /// Authenticate user and generate JWT token.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        return Ok(result);
    }

    /// <summary>
    /// Refresh Access Token
    /// </summary>
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(
        RefreshTokenRequest request)
    {
        var result =
            await _authService.RefreshTokenAsync(request);

        return Ok(result);
    }

    /// <summary>
    /// Logout User
    /// </summary>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        RefreshTokenRequest request)
    {
        await _authService.LogoutAsync(request.RefreshToken);

        return Ok("Logout Successfully");
    }
}