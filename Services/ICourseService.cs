using System.Collections.Generic;
using TmsApi.Entities; 

namespace TmsApi.Services
{
    public interface ICourseService
    {
        IEnumerable<Course> GetAllCourses();
        void AddCourse(string code, string title, int capacity);
    }
}
