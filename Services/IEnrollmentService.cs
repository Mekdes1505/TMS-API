using Tms.Api.Dtos;

namespace TmsApi.Services
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<EnrollmentResponseDto>> GetAllAsync(CancellationToken ct);

        Task<IEnumerable<EnrollmentResponseDto>> GetByCourseIdAsync(int courseId, CancellationToken ct);

        Task<EnrollmentResponseDto?> CreateAsync(int courseId, int studentId, CancellationToken ct);

        Task<IEnumerable<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct);
        Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int enrollmentId, CancellationToken ct);

    }
}
