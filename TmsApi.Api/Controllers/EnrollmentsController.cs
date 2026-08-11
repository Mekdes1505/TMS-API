using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.Enrollments.Commands;
using TmsApi.Application.Enrollments.Queries;

namespace TmsApi.Api.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/enrollments")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EnrollmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Enroll(
            EnrollStudentCommand command,
            CancellationToken ct)
        {
            var result = await _mediator.Send(command, ct);

            return result.Match<IActionResult>(
                onSuccess: created => CreatedAtAction(
                    nameof(GetSchedule),
                    new { studentId = created.StudentId },
                    created
                ),
                onFailure: error =>
                {
                    var status = error.Code switch
                    {
                        "course_not_found" => StatusCodes.Status404NotFound,
                        "course_full" or "already_enrolled" => StatusCodes.Status409Conflict,
                        _ => StatusCodes.Status400BadRequest
                    };

                    return Problem(
                        statusCode: status,
                        title: "Enrollment rejected",
                        detail: error.Message,
                        type: $"https://tms.local/errors/{error.Code}"
                    );
                }
            );
        }

        [HttpGet("{studentId}/schedule")]
        public async Task<IActionResult> GetSchedule(
            int studentId,
            CancellationToken ct)
        {
            var schedule = await _mediator.Send(
                new GetStudentScheduleQuery(studentId), ct);

            return Ok(schedule);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var enrollments = await _mediator.Send(new GetAllEnrollmentQuery(), ct);
            return Ok(enrollments);
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new ApproveEnrollmentCommand(id), ct);

            return result.Match<IActionResult>(
                onSuccess: _ => Ok(new { message = "Enrollment approved" }),
                onFailure: error => Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Approval failed",
                    detail: error.Message,
                    type: $"https://tms.local/errors/{error.Code}"
                )
            );
        }
        

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id, CancellationToken ct)
        {
            var result = await _mediator.Send(new RejectEnrollmentCommand(id), ct);

            return result.Match<IActionResult>(
                onSuccess: _ => Ok(new { message = "Enrollment rejected" }),
                onFailure: error => Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Rejection failed",
                    detail: error.Message,
                    type: $"https://tms.local/errors/{error.Code}"
                )
            );
        }
    }
}
