using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Caching;

namespace TmsApi.Infrastructure.Services
{
    public class CachedCourseService : ICachedCourseService
    {
        private readonly HybridCache _cache;
        private readonly ICourseService _service;
        private readonly ILogger<CachedCourseService> _logger;

        public CachedCourseService(
            HybridCache cache,
            ICourseService service,
            ILogger<CachedCourseService> logger)
        {
            _cache = cache;
            _service = service;
            _logger = logger;
        }

        public async Task<CourseDetailDto> GetCourseAsync(string code, CancellationToken ct)
        {
            var key = CacheKeys.Course(code);
            var dbHit = false;

            var dto = await _cache.GetOrCreateAsync(
                key,
                state: (_service, code),
                factory: async (state, token) =>
                {
                    dbHit = true;
                    _logger.LogInformation("Cache MISS for {Key} fetching from DB", key);

                    var course = await state._service.GetByCodeAsync(state.code, token);
                    if (course == null)
                        throw new KeyNotFoundException($"Course with code {state.code} not found");

                    return new CourseDetailDto
                    {
                        Id = course.Id,
                        Code = course.Code,
                        Title = course.Title,
                        MaxCapacity = course.MaxCapacity,
                        EnrollmentCount = course.Enrollments.Count
                    };
                },
                tags: new[] { CacheKeys.CoursesTag },
                cancellationToken: ct);

            if (!dbHit)
                _logger.LogInformation("Cache HIT for {Key}", key);

            return dto;
        }

        public async Task<List<CourseDetailDto>> GetAllCoursesAsync(CancellationToken ct)
        {
            var key = CacheKeys.CoursesAll;
            var dbHit = false;

            var list = await _cache.GetOrCreateAsync(
                key,
                state: _service,
                factory: async (service, token) =>
                {
                    dbHit = true;
                    _logger.LogInformation("Cache MISS for {Key} fetching from DB", key);

                    var courses = await service.GetAllCoursesAsync(token);
                    return courses.Select(c => new CourseDetailDto
                    {
                        Id = c.Id,
                        Code = c.Code,
                        Title = c.Title,
                        MaxCapacity = c.MaxCapacity,
 EnrollmentCount = c.EnrollmentCount
                    }).ToList();
                },
                tags: new[] { CacheKeys.CoursesTag },
                cancellationToken: ct);

            if (!dbHit)
                _logger.LogInformation("Cache HIT for {Key}", key);

            return list;
        }

        public async Task InvalidateCourseCacheAsync(CancellationToken ct)
        {
            _logger.LogInformation("Invalidating cache tag {Tag}", CacheKeys.CoursesTag);
            await _cache.RemoveByTagAsync(CacheKeys.CoursesTag, ct);
        }
    }
}
