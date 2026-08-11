namespace TmsApi.Application.Dtos;

public class CourseDetailDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
    public int EnrollmentCount { get; set; }
    public List<Tms.Api.Dtos.LinkDto> Links { get; set; } = new();
}

public class CourseListDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
    public int EnrollmentCount { get; set; }
}

public class CourseCreateDto
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
}

public class CourseUpdateDto
{
    public string Title { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
}
