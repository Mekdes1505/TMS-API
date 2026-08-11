namespace TmsApi.Application.Dtos;

public record EnrollmentDto(
     int Id,
     int StudentId,
     int CourseId,
     DateTime EnrolledAt,
     string Status
);
