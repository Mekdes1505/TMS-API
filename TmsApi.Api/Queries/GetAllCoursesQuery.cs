using MediatR;
using TmsApi.Infrastructure.Persistence;

using TmsApi.Application.Dtos;

namespace TmsApi.Application.Features.Courses.Queries
{
    public record GetAllCoursesQuery() : IRequest<List<CourseDetailDto>>;
}
