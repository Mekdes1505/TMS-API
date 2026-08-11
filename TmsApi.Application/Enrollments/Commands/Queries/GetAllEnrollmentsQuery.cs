using MediatR;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Enrollments.Queries
{
    public record GetAllEnrollmentQuery : IRequest<List<EnrollmentDto>>;

    internal class GetAllEnrollmentQueryHandler : IRequestHandler<GetAllEnrollmentQuery, List<EnrollmentDto>>
    {
        private readonly IEnrollmentService enrollmentService;

        public GetAllEnrollmentQueryHandler(IEnrollmentService enrollmentService)
        {
            this.enrollmentService = enrollmentService;
        }

        public async Task<List<EnrollmentDto>> Handle(GetAllEnrollmentQuery request, CancellationToken ct)
        {
            var enrollments = await enrollmentService.GetAllAsync(ct);

            var dtoList = enrollments.Select(e => new EnrollmentDto(
                e.Id,
                e.StudentId,
                e.CourseId,
                e.EnrolledAt,
                e.Status
            )).ToList();

            return dtoList;
        }
    }
}
