using System.Threading;
using System.Threading.Tasks;
using TmsApi.Application.Common;   // ✅ for PagedResponse<T>
using TmsApi.Application.Dtos;    // ✅ for Student DTOs

namespace TmsApi.Application.Interfaces
{
    public interface IStudentService
    {
        Task<StudentDetailDto?> GetByIdAsync(int id, CancellationToken ct);

        Task<PagedResponse<StudentResponseDto>> GetAllAsync(
            int page,
            int pageSize,
            string? search,
            string? orderBy,
            bool descending,
            CancellationToken ct);

        Task<StudentDetailDto> CreateAsync(StudentCreateDto dto, CancellationToken ct);

        Task<bool> UpdateAsync(int id, StudentUpdateDto dto, CancellationToken ct);

        Task<bool> DeleteAsync(int id, CancellationToken ct);

        Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
    }
}
