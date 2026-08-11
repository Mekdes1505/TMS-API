using System.Threading;
using System.Threading.Tasks;
using TmsApi.Domain.Entities;
using TmsApi.Application.Dtos;
namespace TmsApi.Application.Interfaces
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<Enrollment>> GetAllAsync(CancellationToken ct);
        Task<bool> ExistsAsync(int studentId, string courseCode, CancellationToken ct);
        Task AddAsync(Enrollment enrollment, CancellationToken ct);
        Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct);
        Task<Enrollment?> GetByIdAsync(int enrollmentId, CancellationToken ct);
        Task<bool> SetStatusAsync(int enrollmentId, string status, CancellationToken ct);
        Task<List<EnrollmentDto>> GetAllEnrollmentsAsync(CancellationToken ct);
    }
}
