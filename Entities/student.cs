using System.Text.Json.Serialization;

namespace TmsApi.Entities;

public class Student
{
    public int Id { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal GPA { get; set; }
    public bool IsActive { get; set; }
    
   
    public bool IsDeleted { get; set; }

        public uint Version { get; set; }

    [JsonIgnore]
    public List<Enrollment> Enrollments { get; set; } = new();
}