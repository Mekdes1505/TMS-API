using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TmsApi.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        // Track enrollments simply as a list of text descriptions
        private readonly List<string> _enrollments = new();

        public Task<IEnumerable<string>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<string>>(_enrollments);
        }

        public Task AddEnrollmentAsync(string studentName, string courseName)
        {
            // Just save the text directly into the list
            string logEntry = $"Student: {studentName} successfully registered for Course: {courseName}";
            _enrollments.Add(logEntry);

            return Task.CompletedTask;
        }
    }
}