using Tms.Api.Dtos;

namespace TmsApi.Application.Dtos;

public class StudentResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal GPA { get; set; }

    public StudentResponseDto() { }

    public StudentResponseDto(int id, string name, decimal gpa)
    {
        Id = id;
        Name = name;
        GPA = gpa;
    }
}

public class StudentDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal GPA { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public int Version { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }
    public List<LinkDto> Links { get; set; } = new();
}

public class StudentCreateDto
{
    public string Name { get; set; } = string.Empty;
    public decimal GPA { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
}

public class StudentUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public decimal GPA { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
}
