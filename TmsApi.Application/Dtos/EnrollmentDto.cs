using System;

namespace TmsApi.Application.Dtos
{
    public class EnrollmentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;   // ✅ added
        public string CourseName { get; set; } = string.Empty;

        public DateTime EnrolledAt { get; set; }

        private string _status = "Pending";

        // ✅ Constructor with proper parameters
        public EnrollmentDto(int id, int studentId, int courseId,
            string studentName, string courseName, DateTime enrolledAt, string status,
            string courseCode = "")
        {
            Id = id;
            StudentId = studentId;
            CourseId = courseId;
            StudentName = studentName;
            CourseName = courseName;
            CourseCode = courseCode;
            EnrolledAt = enrolledAt;
            Status = status;
        }

        // ✅ Status normalization logic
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
