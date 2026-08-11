namespace TmsApi.Infrastructure.Entities
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        public required Student Student { get; set; }
        public required Course Course { get; set; }
        public string Status { get; set; } = "Pending"; 

    }
}
