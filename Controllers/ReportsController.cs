using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(TmsDbContext context) : ControllerBase
{
    [HttpGet("n-plus-one-trap")]
    public async Task<IActionResult> GetStudentsTrap()
    {
        var students = await context.Students.AsNoTracking().ToListAsync(); // Trip 1
        var outputs = new List<string>();

        foreach (var s in students)
        {
            var count = await context.Enrollments
                .AsNoTracking()
                .CountAsync(e => e.StudentId == s.Id);
                
            outputs.Add($"{s.Name} is registered in: {count} courses");
        }

        return Ok(outputs);
    }

    [HttpGet("n-plus-one-fixed")]
    public async Task<IActionResult> GetStudentsFixed()
    {
        var report = await context.Students
            .AsNoTracking()
            .Select(s => new
            {
                s.Name,
                EnrollmentCount = s.Enrollments.Count
            })
            .ToListAsync();

        return Ok(report);
    }

    [HttpPut("bulk-archive-all")]
    public async Task<IActionResult> BulkArchiveAll()
    {
        int affectedRows = await context.Enrollments
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.IsArchived, true));

        return Ok(new { Message = $"Successfully archived {affectedRows} rows instantly directly on disk." });
    }
    [HttpGet("all-students-including-deleted")]
    public async Task<IActionResult> GetAllStudentsIncludingDeleted(bool deletedOnly = false)
    {
        var allStudents = await context.Students
            .IgnoreQueryFilters()
            .Select(s => new { 
                s.Name, 
                s.IsDeleted, 
                LastUpdated = EF.Property<DateTime>(s, "LastUpdated") // Extracts the invisible shadow timestamp
            })
            .ToListAsync();

            if (deletedOnly)
            {
                allStudents = allStudents.Where(s => s.IsDeleted).ToList();
            }

        return Ok(allStudents);
    }
}