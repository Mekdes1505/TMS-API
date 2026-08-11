using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TmsApi.Application.Dtos;
namespace TmsApi.Application.Enrollments
{
    public interface IEnrollmentRepository
    {
        Task<IEnumerable<EnrollmentDto>> GetAllAsync(CancellationToken cancellationToken);
    }
}
