using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using TmsApi.Data;

namespace TmsApi.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        private readonly TmsDbContext context;

        // ✅ Proper constructor injection
        public TestController(TmsDbContext context)
        {
            this.context = context;
        }

        // ✅ Deferred execution demo
        [HttpGet("deferred")]
        public IActionResult TestDeferred()
        {
            Console.WriteLine("\n>>> STEP 1: Building the query object (no database contact)...");
            var query = context.Students.Where(s => s.GPA >= 3.0m);

            Console.WriteLine(">>> STEP 2: Appending a sorting clause...");
            var orderedQuery = query.OrderBy(s => s.Name);

            Console.WriteLine(">>> STEP 3: Materializing query into a C# List...");
            var results = orderedQuery.ToList(); // Execution happens here

            Console.WriteLine(">>> STEP 4: Materialization finished. List populated.\n");
            return Ok(results);
        }

        // ✅ Translation success demo
        [HttpGet("translation-pass")]
        public IActionResult TestTranslationPass()
        {
            Console.WriteLine("\n>>> STEP 1: Running translatable query...");
            try
            {
                var students = context.Students
                    .Where(s => s.GPA >= 3.5m)   // EF Core can translate this
                    .ToList();

                return Ok(students);
            }
            catch (Exception ex)
            {
                Console.WriteLine($">>> EXCEPTION CAUGHT: {ex.Message}\n");
                return BadRequest(new { Message = ex.Message });
            }
        }

        // ✅ Non-translatable demo
        [HttpGet("translation-fail")]
        public IActionResult TestTranslationFail()
        {
            Console.WriteLine("\n>>> STEP 1: Running non-translatable query...");
            try
            {
                var students = context.Students
                    .Where(s => IsHonorRoll(s.GPA))   // EF Core cannot translate this method
                    .ToList();

                return Ok(students);
            }
            catch (Exception ex)
            {
                Console.WriteLine($">>> EXCEPTION CAUGHT: {ex.Message}\n");
                return BadRequest(new { Message = ex.Message });
            }
        }

        // ✅ Define the helper method
        private static bool IsHonorRoll(decimal gpa)
        {
            return gpa >= 3.5m;
        }
    }
}
