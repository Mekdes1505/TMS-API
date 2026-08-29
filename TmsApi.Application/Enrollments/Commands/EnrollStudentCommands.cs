using MediatR;
using TmsApi.Application.Common;

namespace TmsApi.Application.Enrollments.Commands;

public record EnrollStudentCommand(int StudentId, string CourseId)
  : IRequest<Result<EnrollmentCreated, EnrollmentError>>;

public record EnrollmentCreated(int EnrollmentId, int StudentId, string CourseId)
{
    private int id1;
    private int id2;

    public EnrollmentCreated(int id1, int studentId, int id2)
      : this(id1, studentId, id2.ToString())
    {
        this.id1 = id1;
        this.id2 = id2;
    }

    public string Status { get; set; } = string.Empty;
  public object? Id { get; set; }
}
