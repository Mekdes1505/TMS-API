public record LoginResponse(
    string UserId,
    string Username,
    string Role,
    string AccessToken
);