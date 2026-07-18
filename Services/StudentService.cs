using Microsoft.EntityFrameworkCore;
using Tms.Api.Dtos;
using TmsApi.Data;
using TmsApi.Entities;

namespace TmsApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly TmsDbContext _context;

        public StudentService(TmsDbContext context)
        {
            _context = context;
        }

        // Get all students (paged, searchable, sortable)
        public async Task<PagedResponse<StudentResponseDto>> GetAllAsync(
            int page,
            int pageSize,
            string? search,
            string? orderBy,
            bool descending,
            CancellationToken ct)
        {
            var query = _context.Students.Where(s => !s.IsDeleted);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.Name.Contains(search) || s.RegistrationNumber.Contains(search));

            query = orderBy switch
            {
                "Name" => descending ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name),
                "GPA" => descending ? query.OrderByDescending(s => s.GPA) : query.OrderBy(s => s.GPA),
                _ => query.OrderBy(s => s.Id)
            };

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentResponseDto(s.Id, s.Name, s.GPA))
                .ToListAsync(ct);

            return new PagedResponse<StudentResponseDto>(items, totalCount, page, pageSize);
        }

        // Get student by ID
        public async Task<StudentDetailDto?> GetByIdAsync(int id, CancellationToken ct)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, ct);

            if (student == null) return null;

            return new StudentDetailDto
            {
                Id = student.Id,
                Name = student.Name,
                GPA = student.GPA,
                RegistrationNumber = student.RegistrationNumber,
                Version = student.Version,
                IsDeleted = student.IsDeleted,
                IsActive = student.IsActive
            };
        }

        // Create new student (returns StudentDetailDto)
        public async Task<StudentDetailDto> CreateAsync(StudentCreateDto dto, CancellationToken ct)
        {
            var entity = new Student
            {
                Name = dto.Name,
                GPA = dto.GPA,
                RegistrationNumber = dto.RegistrationNumber,
                IsActive = true,
                IsDeleted = false,
                Version = 1
            };

            _context.Students.Add(entity);
            await _context.SaveChangesAsync(ct);

            return new StudentDetailDto
            {
                Id = entity.Id,
                Name = entity.Name,
                GPA = entity.GPA,
                RegistrationNumber = entity.RegistrationNumber,
                Version = entity.Version,
                IsDeleted = entity.IsDeleted,
                IsActive = entity.IsActive
            };
        }

        // Update student
        public async Task<bool> UpdateAsync(int id, StudentUpdateDto dto, CancellationToken ct)
        {
            var student = await _context.Students.FindAsync(new object[] { id }, ct);
            if (student == null || student.IsDeleted) return false;

            student.Name = dto.Name;
            student.GPA = dto.GPA;
            student.RegistrationNumber = dto.RegistrationNumber;

            await _context.SaveChangesAsync(ct);
            return true;
        }

        // Hard delete student
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var student = await _context.Students.FindAsync(new object[] { id }, ct);
            if (student == null) return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync(ct);
            return true;
        }

        // Soft delete student
        public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct)
        {
            var student = await _context.Students.FindAsync(new object[] { id }, ct);
            if (student == null) return false;

            student.IsDeleted = true;
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }
}
