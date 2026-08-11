using MediatR;
using TmsApi.Application.Dtos;

namespace TmsApi.Application.Features.Courses.Queries
{
    public record GetAllCoursesQuery() : IRequest<List<CourseDetailDto>>;
}
