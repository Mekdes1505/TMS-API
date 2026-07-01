using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
using TmsApi.Entities;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(TmsDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var courses = await context.Courses.ToListAsync();
        return Ok(courses);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Course newCourse)
    {
        context.Courses.Add(newCourse);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = newCourse.Id }, newCourse);
    }
}