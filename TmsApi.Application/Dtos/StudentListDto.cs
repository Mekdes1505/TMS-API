namespace TmsApi.Infrastructure.Dtos
{
    public class StudentListDto
    { public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal GPA { get; set; }

    public string RegistrationNumber { get; set; } = string.Empty;
    public int Version { get; set; }   
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }

    }
}
