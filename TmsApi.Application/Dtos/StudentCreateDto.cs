namespace Tms.Api.Dtos
{
    public record StudentCreateDto(
        string Name,
        decimal GPA,
        string RegistrationNumber);
}
