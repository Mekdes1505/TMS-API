using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.Interfaces;
using TmsApi.Application.Dtos;
using TmsApi.Application.Common;
using Asp.Versioning;

namespace TmsApi.Api.Controllers.V2
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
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

        [HttpGet]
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

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(StudentDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var student = await _studentService.GetByIdAsync(id, ct);
            if (student == null) return NotFound();
            return Ok(student);
        }

        [HttpPost]
        [ProducesResponseType(typeof(StudentDetailDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] StudentCreateDto dto, CancellationToken ct)
        {
            var student = await _studentService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] StudentUpdateDto dto, CancellationToken ct)
        {
            var success = await _studentService.UpdateAsync(id, dto, ct);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var success = await _studentService.DeleteAsync(id, ct);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}/soft-delete")]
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
