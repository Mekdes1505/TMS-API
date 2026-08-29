using MediatR;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Persistence;


namespace TmsApi.Application.Features.Courses.Queries
{
    public class GetCourseQueryHandler : IRequestHandler<GetCourseQuery, CourseDetailDto>
    {
        private readonly ICachedCourseService _cachedService;

        public GetCourseQueryHandler(ICachedCourseService cachedService)
        {
            _cachedService = cachedService;
        }

        public async Task<CourseDetailDto> Handle(GetCourseQuery request, CancellationToken ct)
        {
            return await _cachedService.GetCourseAsync(request.Code, ct);
        }
    }
}
