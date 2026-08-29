using MediatR;
using System.Collections.Generic;
using TmsApi.Application.Dtos;

namespace TmsApi.Application.Enrollments.Queries
{
    public record GetAllEnrollmentsQuery : IRequest<List<EnrollmentDto>>;
}
