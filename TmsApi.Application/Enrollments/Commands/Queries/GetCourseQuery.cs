using MediatR;
using TmsApi.Application.Dtos;

namespace TmsApi.Application.Features.Courses.Queries
{
    public record GetCourseQuery(string Code) : IRequest<CourseDetailDto>;
}
