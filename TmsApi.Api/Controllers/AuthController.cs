using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/v2/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // ---------------- GET AUTH STATUS ----------------
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAuth()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) 
            return Unauthorized(new { message = "Invalid token or session expired." });

        var response = await _authService.GetAuthStatusAsync(userId);
        if (response == null) 
            return NotFound(new { message = "User identity not found." });

        return Ok(response);
    }

    // ---------------- REGISTER ----------------
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var response = await _authService.RegisterAsync(request);
        if (response == null)
            return BadRequest(new { message = "User registration failed. User may already exist." });

        if (!string.IsNullOrEmpty(response.AccessToken))
        {
            SetAuthCookie(response.AccessToken);
        }

        return Ok(response);
    }

    // ---------------- LOGIN ----------------
    [EnableRateLimiting("AuthLimiter")]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);
        if (response == null)
            return Unauthorized(new { detail = "Invalid credentials or account locked." });

        SetAuthCookie(response.AccessToken);

        return Ok(response);
    }

    // ---------------- REFRESH ----------------
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var response = await _authService.RefreshTokenAsync(request);
        if (response == null)
            return Unauthorized(new { detail = "Invalid or expired refresh token." });

        SetAuthCookie(response.AccessToken);

        return Ok(response);
    }

    // Helper method to keep Cookie configuration DRY
    private void SetAuthCookie(string token)
    {
        Response.Cookies.Append("tms_auth", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddMinutes(15)
        });
    }
}