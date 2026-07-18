using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Tms.Api.Dtos;
using TmsApi.Services;

namespace Tms.Api.Controllers
{
    [ApiController]
    [Route("api/courses")] 
    [Tags("Courses")]      
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly LinkGenerator _linkGenerator;

        public CoursesController(ICourseService courseService, LinkGenerator linkGenerator)
        {
            _courseService = courseService;
            _linkGenerator = linkGenerator;
        }

        [HttpGet(Name = nameof(GetCourses))]
        [ProducesResponseType(typeof(PagedResponse<CourseResponseDto>), StatusCodes.Status200OK)]
        [EndpointSummary("List courses with pagination")]
        [EndpointDescription("Returns a paginated, optionally filtered list of TMS courses. PageSize is capped at 50.")]
        public async Task<IActionResult> GetCourses(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? orderBy = null,
            [FromQuery] bool descending = false,
            CancellationToken ct = default)
        {
            var result = await _courseService.GetAllAsync(page, pageSize, search, orderBy, descending, ct);
            return Ok(result);
        }

       
        [HttpGet("{id:int}", Name = nameof(GetCourseById))]
        [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [EndpointSummary("Get a course by ID")]
        [EndpointDescription("Returns course details with HATEOAS links. Returns 404 if the course does not exist.")]
        public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
        {
            var course = await _courseService.GetByIdAsync(id, ct);
            if (course is null) return NotFound();

            var links = new List<LinkDto>
            {
                new(_linkGenerator.GetPathByName(HttpContext, nameof(GetCourseById), new { id })!, "self", "GET"),
                new(_linkGenerator.GetPathByName(HttpContext, nameof(UpdateCourse), new { id })!, "update", "PUT"),
                new(_linkGenerator.GetPathByName(HttpContext, nameof(DeleteCourse), new { id })!, "delete", "DELETE"),
                new(_linkGenerator.GetPathByAction(HttpContext, nameof(EnrollmentsController.GetEnrollments), "Enrollments", new { courseId = id })!, "enrollments", "GET")
            };

            if (course.EnrollmentCount < course.MaxCapacity)
            {
                links.Add(new(_linkGenerator.GetPathByAction(HttpContext, nameof(EnrollmentsController.EnrollStudent), "Enrollments", new { courseId = id })!, "enroll", "POST"));
            }

            var detailDto = new CourseDetailDto
            {
                Id = course.Id,
                Code = course.Code,
                Title = course.Title,
                MaxCapacity = course.MaxCapacity,
                EnrollmentCount = course.EnrollmentCount,
                Links = links
            };

            return Ok(detailDto);
        }

      
        [HttpPost(Name = nameof(CreateCourse))]
        [ProducesResponseType(typeof(CourseResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [EndpointSummary("Create a new course")]
        [EndpointDescription("Creates a course with a unique code. Returns 409 if the course code already exists.")]
        public async Task<IActionResult> CreateCourse([FromBody] CourseCreateDto dto, CancellationToken ct)
        {
            var course = await _courseService.CreateAsync(dto, ct);
            var url = _linkGenerator.GetPathByName(HttpContext, nameof(GetCourseById), new { id = course.Id });
            return Created(url!, course);
        }

     
        [HttpPut("{id:int}", Name = nameof(UpdateCourse))]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] CourseUpdateDto dto, CancellationToken ct)
        {
            var updated = await _courseService.UpdateAsync(id, dto, ct);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}", Name = nameof(DeleteCourse))]
        public async Task<IActionResult> DeleteCourse(int id, CancellationToken ct)
        {
            var deleted = await _courseService.DeleteAsync(id, ct);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
