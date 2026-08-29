

namespace TmsApi.Infrastructure.Dtos
{
    public class CourseCreateDto
    {
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int MaxCapacity { get; set; }
    }
}
