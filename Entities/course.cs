using System.Text.Json.Serialization;

namespace TmsApi.Entities;

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Capacity { get; set; }

    [JsonIgnore]
    public List<Enrollment> Enrollments { get; set; } = new();
}