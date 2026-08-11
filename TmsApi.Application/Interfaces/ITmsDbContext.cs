using TmsApi.Domain.Entities;
namespace TmsApi.Application.Interfaces;
using System.Threading;
using Microsoft.EntityFrameworkCore;
public interface ITmsDbContext
{
    public DbSet<Student> Students { get; }
    public DbSet<Course> Courses { get; }
    public DbSet<Enrollment> Enrollments { get; }
    public DbSet<Certificate> certificates { get; }


    public Task<int> SaveChangesAsync(
    CancellationToken cancellationToken = default);
}