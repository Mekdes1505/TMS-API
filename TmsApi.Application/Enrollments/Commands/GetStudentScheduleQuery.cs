using MediatR;
namespace TmsApi.Application.Enrollments.Queries;
public record GetStudentScheduleQuery(int StudentId) : IRequest<ScheduleDto>;
public record ScheduleDto(int StudentId, List<ScheduleItemDto> Courses);
public record ScheduleItemDto(string CourseId, string Title, string Schedule);
