using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces; // for ITmsDbContext

namespace TmsApi.Application.Enrollments.Queries
{
    public class GetAllEnrollmentsQueryHandler 
        : IRequestHandler<GetAllEnrollmentsQuery, List<EnrollmentDto>>
    {
        private readonly ITmsDbContext _context;

        public GetAllEnrollmentsQueryHandler(ITmsDbContext context)
        {
            _context = context;
        }

        public async Task<List<EnrollmentDto>> Handle(GetAllEnrollmentsQuery request, CancellationToken ct)
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToListAsync(ct);

            var dtoList = enrollments.Select(static e => new EnrollmentDto(
                e.Id,
                e.StudentId,
                e.CourseId,
                e.Student?.Name ?? string.Empty,
                e.Course?.Title ?? string.Empty,
                e.EnrolledAt,
                e.Status
            )).ToList();

            return dtoList;
        }
    }
}
