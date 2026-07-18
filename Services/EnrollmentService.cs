using Microsoft.EntityFrameworkCore;
using Tms.Api.Dtos;
using TmsApi.Data;
using TmsApi.Entities;
namespace TmsApi.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly TmsDbContext _context;

        public EnrollmentService(TmsDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<EnrollmentResponseDto>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Select(e => new EnrollmentResponseDto
                {
                    Id = e.Id,
                    CourseId = e.CourseId,
                    StudentId = e.StudentId,
                    EnrolledAt = e.EnrolledAt
                })
                .ToListAsync(ct);
        }
        public async Task<IEnumerable<EnrollmentResponseDto>> GetByCourseIdAsync(int courseId, CancellationToken ct)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.CourseId == courseId)
                .Select(e => new EnrollmentResponseDto
                {
                    Id = e.Id,
                    CourseId = e.CourseId,
                    StudentId = e.StudentId,
                    EnrolledAt = e.EnrolledAt
                })
                .ToListAsync(ct);
        }

        // Create a new enrollment
        public async Task<EnrollmentResponseDto?> CreateAsync(int courseId, int studentId, CancellationToken ct)
        {
            var enrollment = new Enrollment
            {
                CourseId = courseId,
                StudentId = studentId,
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync(ct);

            return new EnrollmentResponseDto
            {
                Id = enrollment.Id,
                CourseId = enrollment.CourseId,
                StudentId = enrollment.StudentId,
                EnrolledAt = enrollment.EnrolledAt
            };
        }

        // ✅ Step 6: List enrollments for a course
        public async Task<IEnumerable<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.CourseId == courseId)
                .Select(e => new EnrollmentResponseDto
                {
                    Id = e.Id,
                    CourseId = e.CourseId,
                    StudentId = e.StudentId
                })
                .ToListAsync(ct);
        
        
        }
    public async Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int enrollmentId, CancellationToken ct)
    {
        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.Id == enrollmentId, ct);

        if (enrollment == null) return null;

        return new EnrollmentResponseDto
        {
            Id = enrollment.Id,
            StudentId = enrollment.StudentId,
            CourseId = enrollment.CourseId
        };
    }
    
    
    }
}
