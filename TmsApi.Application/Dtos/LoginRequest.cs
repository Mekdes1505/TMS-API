namespace TmsApi.Application.Dtos
{
    public record LoginRequest(string Username, string Password);

    public record RegisterRequest(
        string Username,
        string Password,
        string Email,
        string FirstName,
        string MiddleName,
        string LastName
    );
}
