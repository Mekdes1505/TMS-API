namespace Tms.Api.Dtos
{
    public record StudentUpdateDto(
        string Name,
        decimal GPA,
        string RegistrationNumber);
}
