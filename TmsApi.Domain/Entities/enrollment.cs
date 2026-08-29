namespace TmsApi.Domain.Entities
{
    public class Enrollment
    {
    public string CourseCode { get; set; } = string.Empty;
        public int Id { get; set; }
        public int CourseId { get; set; }   
        public int StudentId { get; set; }

        public DateTime EnrolledAt { get; set; }
        public decimal? Grade { get; set; }
        public bool IsArchived { get; set; }
        public string Status { get; set; } = "Pending";

        public Course Course { get; set; } = null!;
        public Student Student { get; set; } = null!;
    }
}
