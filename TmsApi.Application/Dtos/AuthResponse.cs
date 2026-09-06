namespace TmsApi.Application.Dtos;

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    string? Role
);