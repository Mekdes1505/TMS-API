using MediatR;
using TmsApi.Application.Dtos;
using TmsApi.Infrastructure.Persistence;


namespace TmsApi.Application.Features.Courses.Queries
{
    public record GetCourseQuery(string Code) : IRequest<CourseDetailDto>;
}
