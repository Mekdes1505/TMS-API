using Tms.Api.Dtos;

namespace TmsApi.Services
{
    public interface ICourseService
    {
        Task<CourseDetailDto?> GetByIdAsync(int id, CancellationToken ct);
        Task<PagedResponse<CourseListDto>> GetAllAsync(
            int page,
            int pageSize,
            string? search,
            string? orderBy,
            bool descending,
            CancellationToken ct);

        Task<CourseDetailDto> CreateAsync(CourseCreateDto dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, CourseUpdateDto dto, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<bool> CodeExistsAsync(string code, CancellationToken ct);
    }
}
