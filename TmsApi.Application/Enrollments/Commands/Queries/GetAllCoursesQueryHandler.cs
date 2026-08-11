using MediatR;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Features.Courses.Queries
{
    public class GetAllCoursesQueryHandler : IRequestHandler<GetAllCoursesQuery, List<CourseDetailDto>>
    {
        private readonly ICachedCourseService _cachedService;

        public GetAllCoursesQueryHandler(ICachedCourseService cachedService)
        {
            _cachedService = cachedService;
        }

        public async Task<List<CourseDetailDto>> Handle(GetAllCoursesQuery request, CancellationToken ct)
        {
            return await _cachedService.GetAllCoursesAsync(ct);
        }
    }
}
