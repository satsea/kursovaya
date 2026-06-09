using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AttendanceApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<StudentGroup> StudentGroups => Set<StudentGroup>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ApplicationUser>().Ignore("Two" + "Factor" + "Enabled");
        builder.Entity<ApplicationUser>().Ignore(x => x.PhoneNumber);
        builder.Entity<ApplicationUser>().Ignore(x => x.PhoneNumberConfirmed);
        builder
            .Entity<AttendanceRecord>()
            .HasIndex(x => new { x.LessonId, x.StudentId })
            .IsUnique();
        builder
            .Entity<Student>()
            .HasOne(x => x.ApplicationUser)
            .WithOne()
            .HasForeignKey<Student>(x => x.ApplicationUserId)
            .OnDelete(DeleteBehavior.SetNull);
        builder
            .Entity<Teacher>()
            .HasOne(x => x.ApplicationUser)
            .WithOne()
            .HasForeignKey<Teacher>(x => x.ApplicationUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
