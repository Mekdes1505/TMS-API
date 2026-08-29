using MediatR;
using TmsApi.Application.Common;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Enrollments.Commands
{
    public class RejectEnrollmentHandler
        : IRequestHandler<RejectEnrollmentCommand, Result<Enrollment, EnrollmentError>>
    {
        private readonly IEnrollmentService _enrollmentService;

        public RejectEnrollmentHandler(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        public async Task<Result<Enrollment, EnrollmentError>> Handle(
            RejectEnrollmentCommand request, CancellationToken ct)
        {
            var enrollment = await _enrollmentService.GetByIdAsync(request.EnrollmentId, ct);
            if (enrollment is null)
                return Result<Enrollment, EnrollmentError>.Failure(
                    EnrollmentError.EnrollmentNotFound(request.EnrollmentId));

            var updated = await _enrollmentService.SetStatusAsync(request.EnrollmentId, "Rejected", ct);
            if (!updated)
                return Result<Enrollment, EnrollmentError>.Failure(
                    EnrollmentError.EnrollmentNotFound(request.EnrollmentId));

            enrollment.Status = "Rejected"; // ensure object reflects DB change
            return Result<Enrollment, EnrollmentError>.Success(enrollment);
        }
    }
}
