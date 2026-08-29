namespace TmsApi.Infrastructure.Dtos
{
    public class StudentDetailDto
    {
        public int Id { get; set; }
        public required  string Name { get; set; }
        public decimal GPA { get; set; }
        public required string RegistrationNumber { get; set; }
        public int Version { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public List<LinkDto> Links { get; set; } = new();
    }

}
