namespace TmsApi.Application.Dtos;

public record LoginRequest(
    string Email,
    string Password
);