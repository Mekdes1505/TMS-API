using MediatR;
using TmsApi.Application.Interfaces;
using TmsApi.Application.Dtos;

namespace TmsApi.Application.Enrollments.Queries;

public record GetAllEnrollmentsQuery : IRequest<List<EnrollmentDto>>;

internal class GetAllEnrollmentHandler 
    : IRequestHandler<GetAllEnrollmentsQuery, List<EnrollmentDto>>
{
    private readonly IEnrollmentService enrollmentService;

    public GetAllEnrollmentHandler(IEnrollmentService enrollmentService)
    {
        this.enrollmentService = enrollmentService;
    }

    public async Task<List<EnrollmentDto>> Handle(GetAllEnrollmentsQuery request, CancellationToken ct)
    {
        return await enrollmentService.GetAllEnrollmentsAsync(ct);
    }
}
