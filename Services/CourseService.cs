using Microsoft.EntityFrameworkCore;
using Tms.Api.Dtos;
using TmsApi.Data;
using TmsApi.Entities;
namespace TmsApi.Services
{
    public class CourseService : ICourseService
    {
        private readonly TmsDbContext _context;

        public CourseService(TmsDbContext context)
        {
            _context = context;
        }

        public async Task<CourseDetailDto?> GetByIdAsync(int id, CancellationToken ct)
        {
            var course = await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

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

        public async Task<PagedResponse<CourseListDto>> GetAllAsync(
            int page, int pageSize, string? search, string? orderBy, bool descending, CancellationToken ct)
        {
            var query = _context.Courses.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => EF.Functions.ILike(c.Title, $"%{search}%"));

            var totalCount = await query.CountAsync(ct);

            query = orderBy?.ToLower() switch
            {
                "code" => descending ? query.OrderByDescending(c => c.Code) : query.OrderBy(c => c.Code),
                "title" => descending ? query.OrderByDescending(c => c.Title) : query.OrderBy(c => c.Title),
                _ => query.OrderBy(c => c.Id)
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CourseListDto
                {
                    Id = c.Id,
                    Code = c.Code,
                    Title = c.Title,
                    MaxCapacity = c.MaxCapacity,
                    EnrollmentCount = c.Enrollments.Count
                })
                .ToListAsync(ct);

            return new PagedResponse<CourseListDto>(items, totalCount, page, pageSize);
        }

        public async Task<CourseDetailDto> CreateAsync(CourseCreateDto dto, CancellationToken ct)
        {
            var course = new Course
            {
                Code = dto.Code,
                Title = dto.Title,
                MaxCapacity = dto.MaxCapacity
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

        public async Task<bool> UpdateAsync(int id, CourseUpdateDto dto, CancellationToken ct)
        {
            var course = await _context.Courses.FindAsync(new object[] { id }, ct);
            if (course == null) return false;

            course.Title = dto.Title;
            course.MaxCapacity = dto.MaxCapacity;

            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var course = await _context.Courses.FindAsync(new object[] { id }, ct);
            if (course == null) return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> CodeExistsAsync(string code, CancellationToken ct)
        {
            return await _context.Courses.AnyAsync(c => c.Code == code, ct);
        }
    }
}
