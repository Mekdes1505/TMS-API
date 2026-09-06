using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;
using TmsApi.Application.Services;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<TmsUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly TmsDbContext _context;
    private readonly TokenService _tokenService;

    public AuthService(
        UserManager<TmsUser> userManager,
        RoleManager<IdentityRole> roleManager,
        TmsDbContext context,
        TokenService tokenService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _tokenService = tokenService;
    }

    // ---------------- GET AUTH STATUS ----------------
    public async Task<AuthResponse?> GetAuthStatusAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var roles = await _userManager.GetRolesAsync(user);

        // Fetch active refresh token if present
        var activeRefreshToken = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked && !rt.IsUsed && rt.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(rt => rt.ExpiresAt)
            .FirstOrDefaultAsync();

        // Generate a fresh access token for session continuity
        var accessToken = _tokenService.GenerateJwt(user, roles);

        return new AuthResponse(
            AccessToken: accessToken,
            RefreshToken: activeRefreshToken?.Token ?? string.Empty,
            Role: roles.FirstOrDefault()
        );
    }

    // ---------------- REGISTER ----------------
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        // Check by Email
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null) return null;

        var user = new TmsUser
        {
            UserName = string.IsNullOrWhiteSpace(request.Username) ? request.IdNumber : request.Username,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            IdNumber = request.IdNumber
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) return null;

        // Ensure Role exists and assign
        var role = string.IsNullOrEmpty(request.Role) ? "Student" : request.Role;
        if (!await _roleManager.RoleExistsAsync(role))
            await _roleManager.CreateAsync(new IdentityRole(role));

        await _userManager.AddToRoleAsync(user, role);

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.GenerateJwt(user, roles);
        var refreshToken = await CreateRefreshTokenAsync(user.Id);

        return new AuthResponse(
            AccessToken: accessToken,
            RefreshToken: refreshToken.Token,
            Role: roles.FirstOrDefault()
        );
    }

    // ---------------- LOGIN ----------------
    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        // Try finding user by Email first; if not found, find by Username
        var user = await _userManager.FindByEmailAsync(request.Email) 
                ?? await _userManager.FindByNameAsync(request.Email);

        if (user == null) return null;

        if (await _userManager.IsLockedOutAsync(user)) return null;

        var validPassword = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!validPassword)
        {
            await _userManager.AccessFailedAsync(user);
            return null;
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _tokenService.GenerateJwt(user, roles);
        var refreshToken = await CreateRefreshTokenAsync(user.Id);

        return new AuthResponse(
            AccessToken: accessToken,
            RefreshToken: refreshToken.Token,
            Role: roles.FirstOrDefault()
        );
    }

    // ---------------- REFRESH ----------------
    public async Task<AuthResponse?> RefreshTokenAsync(RefreshRequest request)
    {
        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

        if (storedToken == null) return null;

        // Detect token reuse / theft
        if (storedToken.IsUsed)
        {
            var userTokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == storedToken.UserId)
                .ToListAsync();

            foreach (var t in userTokens) t.IsRevoked = true;
            await _context.SaveChangesAsync();
            return null;
        }

        if (storedToken.IsRevoked || storedToken.ExpiresAt < DateTime.UtcNow) return null;

        storedToken.IsUsed = true;

        var user = await _userManager.FindByIdAsync(storedToken.UserId);
        if (user == null) return null;

        var newRefreshToken = await CreateRefreshTokenAsync(user.Id);

        var roles = await _userManager.GetRolesAsync(user);
        var newAccessToken = _tokenService.GenerateJwt(user, roles);

        return new AuthResponse(
            AccessToken: newAccessToken,
            RefreshToken: newRefreshToken.Token,
            Role: roles.FirstOrDefault()
        );
    }

    // Helper method to generate and save refresh token
    private async Task<RefreshToken> CreateRefreshTokenAsync(string userId)
    {
        var refreshToken = new RefreshToken
        {
            Token = Guid.NewGuid().ToString("N"),
            UserId = userId,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsUsed = false,
            IsRevoked = false
        };

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return refreshToken;
    }
}