using TmsApi.Application.Dtos;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Interfaces
{
    public interface ICourseService
    {
        Task<Course?> GetByCodeAsync(string courseCode, CancellationToken ct);

        Task<IEnumerable<CourseListDto>> GetAllCoursesAsync(CancellationToken ct);
        Task<CourseDetailDto?> GetCourseByIdAsync(int id, CancellationToken ct);
        Task<CourseDetailDto> AddCourseAsync(CourseCreateDto dto, CancellationToken ct);
        Task<bool> UpdateCourseAsync(int id, CourseUpdateDto dto, CancellationToken ct);
        Task<bool> DeleteCourseAsync(int id, CancellationToken ct);
    }
}
