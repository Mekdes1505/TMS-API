using System.Collections.Generic;
using System.Threading.Tasks;

namespace TmsApi.Services
{
    public interface IEnrollmentService
    {
        // This matches the string return type you just wrote in your service!
        Task<IEnumerable<string>> GetAllAsync();
        
        Task AddEnrollmentAsync(string studentName, string courseName);
    }
}