using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.Interfaces;
using TmsApi.Application.Dtos;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Api.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Tags("Courses")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly ILogger<CoursesController> _logger;
        private readonly IAuthorizationService _authorizationService;
        private readonly TmsDbContext _context;

        public CoursesController(
            ICourseService courseService,
            ILogger<CoursesController> logger,
            IAuthorizationService authorizationService,
            TmsDbContext context)
        {
            _courseService = courseService;
            _logger = logger;
            _authorizationService = authorizationService;
            _context = context;
        }

        // ---------------- GET ALL ----------------
        [HttpGet]
        public async Task<IActionResult> GetAllCourses(CancellationToken ct)
        {
            try
            {
                var courses = await _courseService.GetAllCoursesAsync(ct);
                return Ok(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching courses");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while fetching courses.");
            }
        }

        // ---------------- GET BY ID ----------------
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
        {
            try
            {
                var course = await _courseService.GetCourseByIdAsync(id, ct);
                if (course is null) return NotFound();
                return Ok(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching course {CourseId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while fetching the course.");
            }
        }

        // ---------------- ADD ----------------
        [HttpPost]
        [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddCourse([FromBody] CourseCreateDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var course = await _courseService.AddCourseAsync(dto, ct);
                return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid course data");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding course");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while adding the course.");
            }
        }

        // ---------------- UPDATE ----------------
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] CourseUpdateDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var courseEntity = await _context.Courses.FindAsync(id);
                if (courseEntity == null) return NotFound();

                // 🔒 enforce policy
                var authResult = await _authorizationService.AuthorizeAsync(User, courseEntity, "CanEditCourse");
                if (!authResult.Succeeded) return Forbid();

                var updated = await _courseService.UpdateCourseAsync(id, dto, ct);
                if (!updated) return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course {CourseId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the course.");
            }
        }

        // ---------------- DELETE ----------------
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourse(int id, CancellationToken ct)
        {
            try
            {
                var courseEntity = await _context.Courses.FindAsync(id);
                if (courseEntity == null) return NotFound();

                // 🔒 enforce policy
                var authResult = await _authorizationService.AuthorizeAsync(User, courseEntity, "CanEditCourse");
                if (!authResult.Succeeded) return Forbid();

                var deleted = await _courseService.DeleteCourseAsync(id, ct);
                if (!deleted) return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course {CourseId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the course.");
            }
        }
    }
}
