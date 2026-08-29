namespace TmsApi.Infrastructure.Dtos
{
    public record StudentUpdateDto(
        string Name,
        decimal GPA,
        string RegistrationNumber);
}
