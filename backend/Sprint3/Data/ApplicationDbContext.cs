using Microsoft.EntityFrameworkCore;
using Sprint3.Models;

namespace Sprint3.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Person> People => Set<Person>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Professor> Professors => Set<Professor>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<SchoolClass> Classes => Set<SchoolClass>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<AuditRecord> AuditRecords => Set<AuditRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("people");
            entity.HasDiscriminator<string>("person_type")
                .HasValue<Student>("student")
                .HasValue<Professor>("professor");
            entity.Property(person => person.FullName).HasMaxLength(160).IsRequired();
            entity.Property(person => person.Email).HasMaxLength(254).IsRequired();
            entity.Property(person => person.Cpf).HasMaxLength(11).IsRequired();
            entity.Property(person => person.CreatedAtUtc).IsRequired();
            entity.HasIndex(person => person.Email).IsUnique();
            entity.HasIndex(person => person.Cpf).IsUnique();
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(student => student.EnrollmentNumber).HasMaxLength(32).IsRequired();
            entity.HasIndex(student => student.EnrollmentNumber).IsUnique();
        });

        modelBuilder.Entity<Professor>(entity =>
        {
            entity.Property(professor => professor.StaffNumber).HasMaxLength(32).IsRequired();
            entity.HasIndex(professor => professor.StaffNumber).IsUnique();
        });

        modelBuilder.Entity<Discipline>(entity =>
        {
            entity.ToTable("disciplines");
            entity.Property(discipline => discipline.Name).HasMaxLength(100).IsRequired();
            entity.Property(discipline => discipline.Code).HasMaxLength(20).IsRequired();
            entity.Property(discipline => discipline.Description).HasMaxLength(500);
            entity.HasIndex(discipline => discipline.Name).IsUnique();
            entity.HasIndex(discipline => discipline.Code).IsUnique();
        });

        modelBuilder.Entity<SchoolClass>(entity =>
        {
            entity.ToTable("school_classes");
            entity.Property(schoolClass => schoolClass.Name).HasMaxLength(80).IsRequired();
            entity.HasIndex(schoolClass => new
            {
                schoolClass.Name,
                schoolClass.AcademicYear,
                schoolClass.DisciplineId
            }).IsUnique();
            entity.HasOne(schoolClass => schoolClass.Discipline)
                .WithMany(discipline => discipline.Classes)
                .HasForeignKey(schoolClass => schoolClass.DisciplineId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(schoolClass => schoolClass.Professor)
                .WithMany(professor => professor.Classes)
                .HasForeignKey(schoolClass => schoolClass.ProfessorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.ToTable("enrollments");
            entity.HasIndex(enrollment => new { enrollment.StudentId, enrollment.SchoolClassId }).IsUnique();
            entity.HasOne(enrollment => enrollment.Student)
                .WithMany(student => student.Enrollments)
                .HasForeignKey(enrollment => enrollment.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(enrollment => enrollment.SchoolClass)
                .WithMany(schoolClass => schoolClass.Enrollments)
                .HasForeignKey(enrollment => enrollment.SchoolClassId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.ToTable("grades");
            entity.Property(grade => grade.AssessmentName).HasMaxLength(100).IsRequired();
            entity.Property(grade => grade.Value).HasPrecision(4, 2).IsRequired();
            entity.HasIndex(grade => new { grade.EnrollmentId, grade.AssessmentName }).IsUnique();
            entity.HasOne(grade => grade.Enrollment)
                .WithMany(enrollment => enrollment.Grades)
                .HasForeignKey(grade => grade.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(grade => grade.Professor)
                .WithMany()
                .HasForeignKey(grade => grade.ProfessorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.ToTable("user_accounts");
            entity.Property(account => account.Email).HasMaxLength(254).IsRequired();
            entity.Property(account => account.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(account => account.Role).HasMaxLength(32).IsRequired();
            entity.Property(account => account.SessionVersion).IsRequired();
            entity.HasIndex(account => account.Email).IsUnique();
            entity.HasIndex(account => account.ProfessorId).IsUnique();
            entity.HasOne(account => account.Professor)
                .WithMany()
                .HasForeignKey(account => account.ProfessorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditRecord>(entity =>
        {
            entity.ToTable("audit_records");
            entity.Property(entry => entry.ActorRole).HasMaxLength(32).IsRequired();
            entity.Property(entry => entry.Action).HasMaxLength(10).IsRequired();
            entity.Property(entry => entry.Resource).HasMaxLength(180).IsRequired();
            entity.Property(entry => entry.TraceId).HasMaxLength(64).IsRequired();
            entity.Property(entry => entry.OccurredAtUtc).IsRequired();
            entity.HasIndex(entry => entry.OccurredAtUtc);
            entity.HasIndex(entry => entry.ActorAccountId);
        });
    }
}
