namespace TmsApi.Application.Dtos;

public record RegisterRequest(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string Role,
    string IdNumber
);