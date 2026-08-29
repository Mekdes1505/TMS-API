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

        public async Task<bool> ExistsAsync(int studentId, string courseId, CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .AnyAsync(e => e.StudentId == studentId && e.Course.Code == courseId, ct);
        }

        public async Task AddAsync(Enrollment enrollment, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(enrollment.Status))
            {
                enrollment.Status = "Pending";
            }

            enrollment.EnrolledAt = DateTime.UtcNow;

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .Include(e => e.Student)
                .Where(e => e.StudentId == studentId)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<Enrollment>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .Include(e => e.Student)
                .ToListAsync(ct);
        }

        public async Task<Enrollment?> GetByIdAsync(int enrollmentId, CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .Include(e => e.Student)
                .FirstOrDefaultAsync(e => e.Id == enrollmentId, ct);
        }

        public async Task<bool> SetStatusAsync(int enrollmentId, string status, CancellationToken ct)
        {
            var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.Id == enrollmentId, ct);
            if (enrollment is null) return false;

            enrollment.Status = status;
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<List<EnrollmentDto>> GetAllEnrollmentsAsync(CancellationToken ct)
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new EnrollmentDto(
                    e.Id,
                    e.StudentId,
                    e.CourseId,
                    e.Student != null ? e.Student.Name : string.Empty,
                    e.Course != null ? e.Course.Title : string.Empty,
                    e.EnrolledAt,
                    e.Status))
                .ToListAsync(ct);
        }
    }
}
