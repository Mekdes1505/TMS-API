using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
using TmsApi.Entities;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController(TmsDbContext context) : ControllerBase
{
    // GET: api/enrollments
    // Fetches all enrollments, bringing along the Student and Course details
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Enrollment>>> GetEnrollments()
    {
        return await context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .ToListAsync();
    }

    // POST: api/enrollments
    [HttpPost]
    public async Task<ActionResult<Enrollment>> EnrollStudent(Enrollment enrollment)
    {
        // 1. Verify the Student and Course exist in the system first
        var studentExists = await context.Students.AnyAsync(s => s.Id == enrollment.StudentId);
        var courseExists = await context.Courses.AnyAsync(c => c.Id == enrollment.CourseId);

        if (!studentExists || !courseExists)
        {
            return BadRequest("Invalid StudentId or CourseId. Both records must exist.");
        }

        // 2. Clear default navigation properties if provided to prevent accidental nesting inserts
        enrollment.Student = null!;
        enrollment.Course = null!;

        context.Enrollments.Add(enrollment);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEnrollments), new { id = enrollment.Id }, enrollment);
    }
}