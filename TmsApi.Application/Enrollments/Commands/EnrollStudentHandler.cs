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

        public EnrollStudentHandler(
            IEnrollmentService enrollmentService,
            ICourseService courseService)
        {
            _enrollmentService = enrollmentService;
            _courseService = courseService;
        }

        public async Task<Result<EnrollmentCreated, EnrollmentError>> Handle(
            EnrollStudentCommand command,
            CancellationToken ct)
        {
            // 1. Find the course by CourseCode
            var course = await _courseService.GetByCodeAsync(
                command.CourseCode,
                ct);

            if (course is null)
            {
                return Result<EnrollmentCreated, EnrollmentError>.Failure(
                    EnrollmentError.CourseNotFound(command.CourseCode));
            }

            // 2. Check whether the course is full
            if (course.Enrollments.Count >= course.MaxCapacity)
            {
                return Result<EnrollmentCreated, EnrollmentError>.Failure(
                    EnrollmentError.CourseFull(
                        course.Title,
                        course.MaxCapacity));
            }

            // 3. Check whether the student is already enrolled
            if (await _enrollmentService.ExistsAsync(
                command.StudentId,
                command.CourseCode,
                ct))
            {
                return Result<EnrollmentCreated, EnrollmentError>.Failure(
                    EnrollmentError.AlreadyEnrolled(
                        command.StudentId,
                        command.CourseCode));
            }

            // 4. Create enrollment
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
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException pg &&
                      pg.SqlState == "23505")
            {
                // Unique index violation fallback
                return Result<EnrollmentCreated, EnrollmentError>.Failure(
                    EnrollmentError.AlreadyEnrolled(
                        command.StudentId,
                        command.CourseCode));
            }

            // 5. Return success
            return Result<EnrollmentCreated, EnrollmentError>.Success(
                new EnrollmentCreated(
                    enrollment.Id,
                    enrollment.StudentId,
                    command.CourseCode));
        }
    }
}