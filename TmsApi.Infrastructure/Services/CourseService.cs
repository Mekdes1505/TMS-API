using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Infrastructure.Services
{
    public class CourseService : ICourseService
    {
        private readonly TmsDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
        private object? userId;

        public CourseService(TmsDbContext context)
        {
            _context = context;
        }

        
        public async Task<Course?> GetByCodeAsync(string courseId, CancellationToken ct)
        {
            return await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Code == courseId, ct);
        }

      
        public async Task<IEnumerable<CourseListDto>> GetAllCoursesAsync(CancellationToken ct)
        {
            return await _context.Courses
                .AsNoTracking()
                .Select(c => new CourseListDto
                {
                    Id = c.Id,
                    Code = c.Code,
                    Title = c.Title,
                    MaxCapacity = c.MaxCapacity,
                    EnrollmentCount = c.Enrollments.Count
                })
                .ToListAsync(ct);
        }

        public async Task<CourseDetailDto?> GetCourseByIdAsync(int id, CancellationToken ct)
        {
            var course = await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (course == null) return null;

            return new CourseDetailDto
            {
                Id = course.Id,
                Code = course.Code,
                Title = course.Title,
                MaxCapacity = course.MaxCapacity,
                EnrollmentCount = course.Enrollments.Count
            };
        }

        public async Task<CourseDetailDto> AddCourseAsync(CourseCreateDto dto, CancellationToken ct)
        {
            var course = new Course
            {
                Code = dto.Code,
                Title = dto.Title,
                MaxCapacity = dto.MaxCapacity,
        InstructorId = (string)(userId ?? throw new InvalidOperationException("No user id found"))
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync(ct);

            return new CourseDetailDto
            {
                Id = course.Id,
                Code = course.Code,
                Title = course.Title,
                MaxCapacity = course.MaxCapacity,
                EnrollmentCount = 0
            };
        }

        public async Task<bool> UpdateCourseAsync(int id, CourseUpdateDto dto, CancellationToken ct)
        {
            var course = await _context.Courses.FindAsync(new object[] { id }, ct);
            if (course == null) return false;

            course.Title = dto.Title;
            course.MaxCapacity = dto.MaxCapacity;

            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> DeleteCourseAsync(int id, CancellationToken ct)
        {
            var course = await _context.Courses.FindAsync(new object[] { id }, ct);
            if (course == null) return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }
}
