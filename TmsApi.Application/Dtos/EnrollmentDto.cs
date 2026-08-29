using System;

namespace TmsApi.Application.Dtos
{
    public class EnrollmentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }

        private string _status = "Pending";
        private string v1;
        private string v2;

        public EnrollmentDto(int id, int studentId, int courseId, string v1, string v2, DateTime enrolledAt, string status)
        {
            Id = id;
            StudentId = studentId;
            CourseId = courseId;
            this.v1 = v1;
            this.v2 = v2;
            EnrolledAt = enrolledAt;
            Status = status;
        }

        public string Status
        {
            get => string.IsNullOrEmpty(_status) ? "Pending" : _status;
            set
            {
                if (string.Equals(value, "Approved", StringComparison.OrdinalIgnoreCase))
                    _status = "Approved";
                else if (string.Equals(value, "Rejected", StringComparison.OrdinalIgnoreCase))
                    _status = "Rejected";
                else
                    _status = "Pending";
            }
        }
    }
}
