using MediatR;
using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities;
using TmsApi.Application.Dtos;

namespace TmsApi.Application.Enrollments.Persistence
{
    public class GetAllEnrollmentQuery : IRequest<IEnumerable<EnrollmentDto>> { }

    public class GetAllEnrollmentHandler 
        : IRequestHandler<GetAllEnrollmentQuery, IEnumerable<EnrollmentDto>>
    {
        private readonly TmsDbContext _context;

        public GetAllEnrollmentHandler(TmsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EnrollmentDto>> Handle(
            GetAllEnrollmentQuery request,
            CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new EnrollmentDto(
                    e.Id,
                    e.StudentId,
                    e.CourseId,
                    e.Student.Name,
                    e.Course.Title,
                    e.EnrolledAt,
                    e.Status
                ))
                .ToListAsync(ct);
        }
    }
}
