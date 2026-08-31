using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TmsApi.Application.Enrollments.Commands;
using TmsApi.Application.Enrollments.Queries;
using TmsApi.Api.Hubs;
using TmsApi.Application.Dtos;
using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Application.Enrollments.Persistence;

namespace TmsApi.Api.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/enrollments")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IHubContext<TmsHub> _hubContext;
        private readonly TmsDbContext _context;

        public EnrollmentsController(
            IMediator mediator,
            IHubContext<TmsHub> hubContext,
            TmsDbContext context)
        {
            _mediator = mediator;
            _hubContext = hubContext;
            _context = context;
        }

        // ✅ Enroll endpoint with duplicate check
        [HttpPost]
        public async Task<IActionResult> Enroll([FromBody] EnrollStudentCommand command, CancellationToken ct)
        {
            var alreadyEnrolled = await _mediator.Send(
                new CheckEnrollmentExistsQuery(command.StudentId, command.CourseCode), ct);

            if (alreadyEnrolled)
            {
                return Conflict(new
                {
                    code = "already_enrolled",
                    message = "Student is already enrolled in this course."
                });
            }

            var result = await _mediator.Send(command, ct);

            return await result.Match<Task<IActionResult>>(
                async created =>
                {
                    created.Status = "Pending";

                    // Reload with Student + Course
                    var enrollment = await _context.Enrollments
                        .Include(e => e.Student)
                        .Include(e => e.Course)
                        .FirstOrDefaultAsync(e => e.Id.ToString() == created.Id, ct);

                    if (enrollment != null)
                    {
                        var dto = new EnrollmentDto(
                            enrollment.Id,
                            enrollment.StudentId,
                            enrollment.CourseId,
                            enrollment.Student.Name,
                            enrollment.Course.Title,
                            enrollment.EnrolledAt,
                            enrollment.Status
                        )
                        {
                            StudentName = enrollment.Student.Name,
                            CourseName = enrollment.Course.Title,
                            CourseCode = enrollment.Course.Code
                        };

                        await _hubContext.Clients.All.SendAsync("ReceiveEnrollmentUpdated", dto);
                    }

                    return CreatedAtAction(
                        nameof(GetSchedule),
                        new { studentId = created.StudentId },
                        created
                    );
                },
                error =>
                {
                    var status = error.Code switch
                    {
                        "course_not_found" => StatusCodes.Status404NotFound,
                        "course_full" or "already_enrolled" => StatusCodes.Status409Conflict,
                        _ => StatusCodes.Status400BadRequest
                    };

                    return Task.FromResult<IActionResult>(
                        Problem(
                            statusCode: status,
                            title: "Enrollment rejected",
                            detail: error.Message,
                            type: $"https://tms.local/errors/{error.Code}"
                        )
                    );
                }
            );
        }

        [HttpPost("single")]
        public async Task<IActionResult> EnrollSingle([FromBody] EnrollStudentCommand command, CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpGet("{studentId}/schedule")]
        public async Task<IActionResult> GetSchedule(int studentId, CancellationToken ct)
        {
            var schedule = await _mediator.Send(new GetStudentScheduleQuery(studentId), ct);
            return Ok(schedule);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var enrollments = await _mediator.Send(new GetAllEnrollmentQuery(), ct);
            return Ok(enrollments);
        }

        // ✅ EF Core query to return StudentName, CourseCode, CourseName
        [HttpGet("api/v2/enrollments")]
        public async Task<ActionResult<IEnumerable<EnrollmentDto>>> GetEnrollments(CancellationToken ct)
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new EnrollmentDto(
                    e.Id,
                    e.StudentId,
                    e.CourseId,
                    e.Student.Name,
                    e.Course.Title,
                    e.EnrolledAt,
                    e.Status
                )
                {
                    StudentName = e.Student.Name,
                    CourseName = e.Course.Title,
                    CourseCode = e.Course.Code
                })
                .ToListAsync(ct);

            return Ok(enrollments);
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new ApproveEnrollmentCommand(id), ct);

            return await result.Match<Task<IActionResult>>(
                async updated =>
                {
                    var enrollment = await _context.Enrollments
                        .Include(e => e.Student)
                        .Include(e => e.Course)
                        .FirstOrDefaultAsync(e => e.Id == id, ct);

                    if (enrollment != null)
                    {
                        var dto = new EnrollmentDto(
                            enrollment.Id,
                            enrollment.StudentId,
                            enrollment.CourseId,
                            enrollment.Student.Name,
                            enrollment.Course.Title,
                            enrollment.EnrolledAt,
                            enrollment.Status
                        )
                        {
                            StudentName = enrollment.Student.Name,
                            CourseName = enrollment.Course.Title,
                            CourseCode = enrollment.Course.Code
                        };

                        await _hubContext.Clients.All.SendAsync("ReceiveEnrollmentUpdated", dto);
                    }

                    return Ok(updated);
                },
                error => Task.FromResult<IActionResult>(
                    Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Approval failed",
                        detail: error.Message,
                        type: $"https://tms.local/errors/{error.Code}"
                    )
                )
            );
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new RejectEnrollmentCommand(id), ct);

            return await result.Match<Task<IActionResult>>(
                async updated =>
                {
                    var enrollment = await _context.Enrollments
                        .Include(e => e.Student)
                        .Include(e => e.Course)
                        .FirstOrDefaultAsync(e => e.Id == id, ct);

                    if (enrollment != null)
                    {
                        var dto = new EnrollmentDto(
                            enrollment.Id,
                            enrollment.StudentId,
                            enrollment.CourseId,
                            enrollment.Student.Name,
                            enrollment.Course.Title,
                            enrollment.EnrolledAt,
                            enrollment.Status
                        )
                        {
                            StudentName = enrollment.Student.Name,
                            CourseName = enrollment.Course.Title,
                            CourseCode = enrollment.Course.Code
                        };

                        await _hubContext.Clients.All.SendAsync("ReceiveEnrollmentUpdated", dto);
                    }

                    return Ok(updated);
                },
                error => Task.FromResult<IActionResult>(
                    Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Rejection failed",
                        detail: error.Message,
                        type: $"https://tms.local/errors/{error.Code}"
                    )
                )
            );
        }
    }
}
