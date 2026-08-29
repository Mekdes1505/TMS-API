namespace TmsApi.Infrastructure.Dtos;
public record CourseResponseDto(
int Id,
string Code,
string title,
int MaxCapacity,
int EnrollmentCount);
