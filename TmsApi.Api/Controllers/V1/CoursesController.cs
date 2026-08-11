using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.Interfaces;
using TmsApi.Application.Dtos;
using Asp.Versioning;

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

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses(CancellationToken ct)
        {
            var courses = await _courseService.GetAllCoursesAsync(ct);
            return Ok(courses);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
        {
            var course = await _courseService.GetCourseByIdAsync(id, ct);
            if (course is null) return NotFound();
            return Ok(course);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddCourse([FromBody] CourseCreateDto dto, CancellationToken ct)
        {
            var course = await _courseService.AddCourseAsync(dto, ct);
            return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] CourseUpdateDto dto, CancellationToken ct)
        {
            var updated = await _courseService.UpdateCourseAsync(id, dto, ct);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourse(int id, CancellationToken ct)
        {
            var deleted = await _courseService.DeleteCourseAsync(id, ct);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
