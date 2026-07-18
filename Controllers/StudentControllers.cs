using Microsoft.AspNetCore.Mvc;
using Tms.Api.Dtos;
using TmsApi.Services;

namespace TmsApi.Controllers
{
    [ApiController]
    [Route("api/students")]
    [Tags("Students")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/students
        [HttpGet]
        [EndpointSummary("Get all students (paged, searchable, sortable)")]
        [ProducesResponseType(typeof(PagedResponse<StudentResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string? orderBy = "Name",
            bool descending = false,
            CancellationToken ct = default)
        {
            var students = await _studentService.GetAllAsync(page, pageSize, search, orderBy, descending, ct);
            return Ok(students);
        }

        // GET: api/students/{id}
        [HttpGet("{id}")]
        [EndpointSummary("Get student details")]
        [ProducesResponseType(typeof(StudentDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var student = await _studentService.GetByIdAsync(id, ct);
            if (student == null) return NotFound();
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        [EndpointSummary("Create a new student")]
        [ProducesResponseType(typeof(StudentDetailDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] StudentCreateDto dto, CancellationToken ct)
        {
            var student = await _studentService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        // PUT: api/students/{id}
        [HttpPut("{id}")]
        [EndpointSummary("Update student details")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] StudentUpdateDto dto, CancellationToken ct)
        {
            var success = await _studentService.UpdateAsync(id, dto, ct);
            if (!success) return NotFound();
            return NoContent();
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        [EndpointSummary("Delete a student permanently")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var success = await _studentService.DeleteAsync(id, ct);
            if (!success) return NotFound();
            return NoContent();
        }

        // DELETE: api/students/{id}/soft-delete
        [HttpDelete("{id}/soft-delete")]
        [EndpointSummary("Soft delete a student")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SoftDelete(int id, CancellationToken ct)
        {
            var success = await _studentService.SoftDeleteAsync(id, ct);
            if (!success) return NotFound();

            return Ok(new { Message = $"Student {id} moved to recycle bin successfully." });
        }
    }
}
