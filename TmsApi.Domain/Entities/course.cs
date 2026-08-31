namespace TmsApi.Domain.Entities;

public class Course
{
    public int id; 

    public int Id { get; set; }
    public required string Code { get; set; } = string.Empty;
    public required string Title { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
    public required string InstructorId { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public static implicit operator string(Course course)
{
    return course.Code; 
}}

