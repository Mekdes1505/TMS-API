using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Infrastructure.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly TmsDbContext _context;

        public EnrollmentService(TmsDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(int studentId, string courseCode, CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .AnyAsync(e => e.StudentId == studentId && e.Course.Code == courseCode, ct);
        }

        public async Task AddAsync(Enrollment enrollment, CancellationToken ct)
        {
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId)
                .ToListAsync(ct);
        }

    
public async Task<IEnumerable<Enrollment>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .ToListAsync(ct);
        }

        public async Task<Enrollment?> GetByIdAsync(int enrollmentId, CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == enrollmentId, ct);
        }

        public async Task<bool> SetStatusAsync(int enrollmentId, string status, CancellationToken ct)
        {
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.Id == enrollmentId, ct);
            if (enrollment is null)
                return false;

            enrollment.Status = status;
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public Task<List<EnrollmentDto>> GetAllEnrollmentsAsync(CancellationToken ct)
        {
           return _context.Enrollments
                .Include(e => e.Course)
                .Select(e => new EnrollmentDto(
                    e.Id,
                    e.StudentId,
                    e.CourseId,
                    e.EnrolledAt,
                    e.Status
                ))
                .ToListAsync(ct);
        }

    }
}
