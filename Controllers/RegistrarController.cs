using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using TmsApi.Data;

namespace TmsApi.Controllers
{
    [ApiController]
    [Route("api/registrar")]
    public class RegistrarController : ControllerBase
    {
        private readonly TmsDbContext context;

        public RegistrarController(TmsDbContext context)
        {
            this.context = context;
        }

        // 1. Active students with GPA >= 3.0
        [HttpGet("active-students-count")]
        public async Task<IActionResult> GetActiveStudentsCount()
        {
            var count = await context.Students
                .Where(s => s.IsActive && s.GPA >= 3.0m)
                .CountAsync();
            return Ok(count);
        }

        // 2. Courses with most enrollments
        [HttpGet("courses-most-enrollments")]
        public async Task<IActionResult> GetCoursesMostEnrollments()
        {
            var list = await context.Courses
                .Select(c => new
                {
                    c.Title,
                    EnrollmentCount = c.Enrollments.Count
                })
                .OrderByDescending(x => x.EnrollmentCount)
                .ToListAsync();
            return Ok(list);
        }

        // 3. Average GPA per course
        [HttpGet("average-gpa-per-course")]
        public async Task<IActionResult> GetAverageGpaPerCourse()
        {
            var list = await context.Enrollments
                .GroupBy(e => e.Course.Title)
                .Select(g => new
                {
                    Course = g.Key,
                    AverageGPA = g.Average(e => e.Student.GPA)
                })
                .ToListAsync();
            return Ok(list);
        }

        // 4. Students with zero enrollments (Approach A)
        [HttpGet("students-no-enrollments-a")]
        public async Task<IActionResult> GetStudentsNoEnrollmentsA()
        {
            var list = await context.Students
                .Where(s => !s.Enrollments.Any())
                .Select(s => s.Name)
                .ToListAsync();
            return Ok(list);
        }

        // 4. Students with zero enrollments (Approach B)
        [HttpGet("students-no-enrollments-b")]
        public async Task<IActionResult> GetStudentsNoEnrollmentsB()
        {
            var list = await context.Students
                .GroupJoin(context.Enrollments,
                    s => s.Id,
                    e => e.StudentId,
                    (s, es) => new { s, es })
                .SelectMany(x => x.es.DefaultIfEmpty(),
                    (x, e) => new { x.s, e })
                .Where(x => x.e == null)
                .Select(x => x.s.Name)
                .ToListAsync();
            return Ok(list);
        }
    }
}
