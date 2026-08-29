using TmsApi.Application.Common;
using TmsApi.Domain.Entities;
using TmsApi.Application.Enrollments.Commands;
using TmsApi.Application.Interfaces;
using MediatR;

namespace TmsApi.Application.Enrollments.Commands
{
    public class ApproveEnrollmentHandler 
        : IRequestHandler<ApproveEnrollmentCommand, Result<Enrollment, EnrollmentError>>
    {
        private readonly IEnrollmentService _enrollmentService;

        public ApproveEnrollmentHandler(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        public async Task<Result<Enrollment, EnrollmentError>> Handle(
            ApproveEnrollmentCommand request, CancellationToken ct)
        {
            var enrollment = await _enrollmentService.GetByIdAsync(request.EnrollmentId, ct);
            if (enrollment is null)
                return Result<Enrollment, EnrollmentError>.Failure(
                    EnrollmentError.EnrollmentNotFound(request.EnrollmentId));

            var updated = await _enrollmentService.SetStatusAsync(request.EnrollmentId, "Approved", ct);
            if (!updated)
                return Result<Enrollment, EnrollmentError>.Failure(
                    EnrollmentError.EnrollmentNotFound(request.EnrollmentId));

            enrollment.Status = "Approved"; // ensure object reflects DB change
            return Result<Enrollment, EnrollmentError>.Success(enrollment);
        }
    }
}
