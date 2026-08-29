using MediatR;
using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities; // adjust if your Enrollment entity lives elsewhere

// ✅ Use string for CourseCode instead of int
public record CheckEnrollmentExistsQuery(int StudentId, string CourseCode) : IRequest<bool>;

public class CheckEnrollmentExistsHandler : IRequestHandler<CheckEnrollmentExistsQuery, bool>
{
    private readonly TmsDbContext _context;

    public CheckEnrollmentExistsHandler(TmsDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(CheckEnrollmentExistsQuery request, CancellationToken ct)
    {
        // Compare against the CourseCode column in your Enrollment entity
        return await _context.Enrollments
            .AnyAsync(e => e.StudentId == request.StudentId 
                        && e.CourseCode == request.CourseCode, ct);
    }
}
