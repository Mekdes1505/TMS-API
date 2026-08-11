using MediatR;
using TmsApi.Application.Common;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Enrollments.Commands
{
    public class ApproveEnrollmentHandler : IRequestHandler<ApproveEnrollmentCommand, Result<Unit, EnrollmentError>>
    {
        private readonly IEnrollmentService _enrollmentService;

        public ApproveEnrollmentHandler(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        public async Task<Result<Unit, EnrollmentError>> Handle(ApproveEnrollmentCommand request, CancellationToken ct)
        {
            var enrollment = await _enrollmentService.GetByIdAsync(request.EnrollmentId, ct);
            if (enrollment is null)
                return Result<Unit, EnrollmentError>.Failure(EnrollmentError.EnrollmentNotFound(request.EnrollmentId));

            var updated = await _enrollmentService.SetStatusAsync(request.EnrollmentId, "Approved", ct);
            if (!updated)
                return Result<Unit, EnrollmentError>.Failure(EnrollmentError.EnrollmentNotFound(request.EnrollmentId));

            return Result<Unit, EnrollmentError>.Success(Unit.Value);
        }
    }
}
