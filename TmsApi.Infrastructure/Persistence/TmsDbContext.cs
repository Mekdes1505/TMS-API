namespace TmsApi.Infrastructure.Persistence;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TmsApi.Domain.Entities;

using TmsApi.Infrastructure.Identity;

public class TmsDbContext : IdentityDbContext<TmsUser>
{
public TmsDbContext(DbContextOptions<TmsDbContext> options) :
base(options) { }

public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Certificate> Certificates => Set<Certificate>();

   protected override void OnModelCreating(ModelBuilder b)
{
    b.ApplyConfigurationsFromAssembly(typeof(TmsDbContext).Assembly);

    b.Entity<Enrollment>()
        .HasIndex(e => new { e.StudentId, e.CourseId })
        .IsUnique();

    b.Entity<Student>(entity =>
    {
        entity.ToTable("Students");
        entity.HasKey(s => s.Id);

        entity.Property(s => s.Id).HasColumnName("Id").ValueGeneratedOnAdd();
        entity.Property(s => s.RegistrationNumber).HasColumnName("RegistrationNumber").HasMaxLength(20);
        entity.Property(s => s.Name).HasColumnName("Name").HasMaxLength(100);
        entity.Property(s => s.GPA).HasColumnName("GPA").HasColumnType("numeric(3,2)");
        entity.Property(s => s.IsActive).HasColumnName("IsActive").HasDefaultValue(true);
        entity.Property(s => s.IsDeleted).HasColumnName("IsDeleted").HasDefaultValue(false);
        entity.Property(s => s.Version).HasColumnName("Version").HasDefaultValue(1);
    });

    base.OnModelCreating(b);
}

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Student>())
        {
            if (entry.State == EntityState.Added ||
                entry.State == EntityState.Modified)
            {
                var property = entry.Property("LastUpdated");
                if (property != null)
                {
                    property.CurrentValue = DateTime.UtcNow;
                }
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
