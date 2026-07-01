using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
using TmsApi.Entities;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController(TmsDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await context.Students.ToListAsync();
        return Ok(students);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(int id, [FromBody] Student incoming)
    {
        var existing = await context.Students.FirstOrDefaultAsync(s => s.Id == id);
        if (existing == null) return NotFound();

        existing.Version = incoming.Version;
        existing.Name = incoming.Name;
        existing.GPA = incoming.GPA;
        existing.IsActive = incoming.IsActive;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
          
            return Conflict(new { Message = "Concurrency Lock Block! This data was updated by another user while you were typing." });
        }

        return Ok(existing);
    }

    [HttpDelete("{id}/soft-delete")]
    public async Task<IActionResult> SoftDelete(int id)
    {
        var student = await context.Students.FirstOrDefaultAsync(s => s.Id == id);
        if (student == null) return NotFound();

       
        student.IsDeleted = true;
        await context.SaveChangesAsync();

        return Ok(new { Message = $"Student {student.Name} moved to recycle bin successfully." });
    }
}