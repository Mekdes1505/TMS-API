using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TmsApi.Entities;

public class Course
{
    public int Id { get; set; }
    public required  string Code { get; set; } = string.Empty;
    public required  string Title { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
public ICollection<Enrollment> Enrollments {get; set;} = [];
  public void Configure(EntityTypeBuilder<Course>builder)
{
builder.HasKey(c => c.Id);
builder.Property(c => c.Code).IsRequired().HasMaxLength(10);
builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
builder.HasIndex(c => c.Code).IsUnique();
builder.HasMany(c => c.Enrollments)
.WithOne(e => e.Course).HasForeignKey(e => e.CourseId);
}  
 //public List<Enrollment> Enrollments { get; set; } = new();
}