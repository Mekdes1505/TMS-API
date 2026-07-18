using Microsoft.AspNetCore.Mvc;
using Tms.Api.Dtos;
using TmsApi.Services;

namespace Tms.Api.Controllers
{
    [ApiController]
    [Route("api/courses/{courseId:int}/enrollments")]
    [Tags("Enrollments")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;

        public EnrollmentsController(IEnrollmentService enrollmentService, ICourseService courseService)
        {
            _enrollmentService = enrollmentService;
            _courseService = courseService;
        }

        // GET /api/courses/{courseId}/enrollments
        [HttpGet(Name = nameof(GetEnrollments))]
        public async Task<IActionResult> GetEnrollments(int courseId, CancellationToken ct)
        {
            var course = await _courseService.GetByIdAsync(courseId, ct);
            if (course == null) return NotFound();

            var enrollments = await _enrollmentService.GetByCourseAsync(courseId, ct);
            return Ok(enrollments);
        }

        // GET /api/courses/{courseId}/enrollments/{id}
        [HttpGet("{id:int}", Name = nameof(GetEnrollment))]
        public async Task<IActionResult> GetEnrollment(int courseId, int id, CancellationToken ct)
        {
            var course = await _courseService.GetByIdAsync(courseId, ct);
            if (course == null) return NotFound();

            var enrollment = await _enrollmentService.GetByIdAsync(courseId, id, ct);
            if (enrollment == null) return NotFound();

            return Ok(enrollment);
        }

        // POST /api/courses/{courseId}/enrollments
        [HttpPost(Name = nameof(EnrollStudent))]
        public async Task<IActionResult> EnrollStudent(int courseId, [FromBody] EnrollStudentRequestDto dto, CancellationToken ct)
        {
            var course = await _courseService.GetByIdAsync(courseId, ct);
            if (course == null) return NotFound();

            if (course.EnrollmentCount >= course.MaxCapacity)
                return Conflict(new ProblemDetails { Title = "Course is full" });

            var enrollment = await _enrollmentService.CreateAsync(courseId, dto.StudentId, ct);
            if (enrollment == null)
                return BadRequest(new ValidationProblemDetails { Title = "Invalid enrollment request" });

            return CreatedAtRoute(nameof(GetEnrollment), new { courseId, id = enrollment.Id }, enrollment);
        }
    }
}
