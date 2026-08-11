using MediatR;
using TmsApi.Application.Interfaces;
using TmsApi.Application.Dtos; // where CourseUpdateDto lives

namespace TmsApi.Application.Features.Courses.Commands
{
    public class UpdateCourseHandler : IRequestHandler<UpdateCourseCommand, bool>
    {
        private readonly ICourseService _service;
        private readonly ICachedCourseService _cachedService;

        public UpdateCourseHandler(ICourseService service, ICachedCourseService cachedService)
        {
            _service = service;
            _cachedService = cachedService;
        }

        public async Task<bool> Handle(UpdateCourseCommand command, CancellationToken ct)
        {
            var course = await _service.GetByCodeAsync(command.Code, ct);
            if (course == null) return false;

            var dto = new CourseUpdateDto
            {
                Title = command.Title,
                MaxCapacity = command.MaxCapacity
            };

            var updated = await _service.UpdateCourseAsync(course.Id, dto, ct);
            if (!updated) return false;

            await _cachedService.InvalidateCourseCacheAsync(ct);

            return true;
        }
    }
}
