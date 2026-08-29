namespace TmsApi.Infrastructure.Dtos
{
    public record StudentCreateDto(
        string Name,
        decimal GPA,
        string RegistrationNumber);
}
