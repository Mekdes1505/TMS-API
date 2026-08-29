using MediatR;
using TmsApi.Application.Common;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Enrollments.Commands
{
    public record RejectEnrollmentCommand(int EnrollmentId) 
        : IRequest<Result<Enrollment, EnrollmentError>>;
}
