namespace TmsApi.Infrastructure.Dtos
{
    public class CourseUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public int MaxCapacity { get; set; }
    }
}
