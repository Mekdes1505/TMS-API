using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TmsApi.Application.Common;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;

namespace TmsApi.Application.Enrollments.Commands
{
    public class EnrollStudentHandler 
        : IRequestHandler<EnrollStudentCommand, Result<EnrollmentCreated, EnrollmentError>>
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;

        public EnrollStudentHandler(IEnrollmentService enrollmentService, ICourseService courseService)
        {
            _enrollmentService = enrollmentService;
            _courseService = courseService;
        }

        public async Task<Result<EnrollmentCreated, EnrollmentError>> Handle(
            EnrollStudentCommand command, CancellationToken ct)
        {
            var course = await _courseService.GetByCodeAsync(command.CourseId, ct);
            if (course is null)
                return Result<EnrollmentCreated, EnrollmentError>.Failure(
                    EnrollmentError.CourseNotFound(command.CourseId));

            if (course.Enrollments.Count >= course.MaxCapacity)
                return Result<EnrollmentCreated, EnrollmentError>.Failure(
                    EnrollmentError.CourseFull(course.Title, course.MaxCapacity));

            if (await _enrollmentService.ExistsAsync(command.StudentId, command.CourseId, ct))
                return Result<EnrollmentCreated, EnrollmentError>.Failure(
                    EnrollmentError.AlreadyEnrolled(command.StudentId, command.CourseId));

            var enrollment = new Enrollment
            {
                StudentId = command.StudentId,
                CourseId = course.Id,
                EnrolledAt = DateTime.UtcNow,
                Status = "Pending"
            };

            try
            {
                await _enrollmentService.AddAsync(enrollment, ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg && pg.SqlState == "23505")
            {
                // Unique index violation fallback
                return Result<EnrollmentCreated, EnrollmentError>.Failure(
                    EnrollmentError.AlreadyEnrolled(command.StudentId, command.CourseId));
            }

            return Result<EnrollmentCreated, EnrollmentError>.Success(
                new EnrollmentCreated(enrollment.Id, enrollment.StudentId, command.CourseId));
        }
    }
}
