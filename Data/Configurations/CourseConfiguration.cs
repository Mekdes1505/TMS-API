using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Entities;

namespace TmsApi.Data.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        // Map to table
        builder.ToTable("Courses");

        // Primary key
        builder.HasKey(c => c.Id);

        // Code property
        builder.Property(c => c.Code)
            .IsRequired()
            .HasMaxLength(10);

        // 👇 Unique index on Code
        builder.HasIndex(c => c.Code)
            .IsUnique();

        // Title property
        builder.Property(c => c.Title)
            .IsRequired()
            .HasMaxLength(150);

        // MaxCapacity property
        builder.Property(c => c.MaxCapacity)
            .IsRequired();

        // Relationship: Course → Enrollments
        builder.HasMany(c => c.Enrollments)
            .WithOne(e => e.Course)
            .HasForeignKey(e => e.CourseId);
    }
}
