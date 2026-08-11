// using Microsoft.EntityFrameworkCore;
// using TmsApi.Application.Enrollments;
// using TmsApi.Infrastructure.Data;
// using TmsApi.Application.Dtos;
// namespace TmsApi.Infrastructure.Services
// {
//     public class EnrollmentRepository : IEnrollmentRepository
//     {
//         private readonly AppDbContext _context;

//         public EnrollmentRepository(AppDbContext context)
//         {
//             _context = context;
//         }

//         public async Task<IEnumerable<EnrollmentDto>> GetAllAsync(CancellationToken cancellationToken)
//         {
//             return await _context.Enrollments
//                 .Select(e => new EnrollmentDto
//                 {
//                     Id = e.Id,
//                     StudentId = e.StudentId,
//                     CourseId = e.CourseId,
//                     EnrolledAt = e.EnrolledAt,
//                     Status = e.Status

                  
//                 })
//                 .ToListAsync(cancellationToken);
//         }

//         Task<IEnumerable<Application.Enrollments.EnrollmentDto>> IEnrollmentRepository.GetAllAsync(CancellationToken cancellationToken)
//         {
//             throw new NotImplementedException();
//         }
//     }
// }
