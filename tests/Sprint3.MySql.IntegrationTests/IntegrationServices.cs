using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Sprint3.Data;
using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories;
using Sprint3.Security;
using Sprint3.Services;

internal sealed class IntegrationServices
{
    private IntegrationServices(
        IStudentService students,
        IProfessorService professors,
        IDisciplineService disciplines,
        ISchoolClassService classes,
        IEnrollmentService enrollments,
        IGradeService grades,
        IStudentAverageService averages,
        IAuthService auth)
    {
        Students = students;
        Professors = professors;
        Disciplines = disciplines;
        Classes = classes;
        Enrollments = enrollments;
        Grades = grades;
        Averages = averages;
        Auth = auth;
    }

    public IStudentService Students { get; }
    public IProfessorService Professors { get; }
    public IDisciplineService Disciplines { get; }
    public ISchoolClassService Classes { get; }
    public IEnrollmentService Enrollments { get; }
    public IGradeService Grades { get; }
    public IStudentAverageService Averages { get; }
    public IAuthService Auth { get; }

    public static IntegrationServices Create(ApplicationDbContext db, decimal passingScore = 6m)
    {
        var students = new StudentRepository(db);
        var professors = new ProfessorRepository(db);
        var disciplines = new DisciplineRepository(db);
        var classes = new SchoolClassRepository(db);
        var enrollments = new EnrollmentRepository(db);
        var grades = new GradeRepository(db);
        var accounts = new UserAccountRepository(db);
        var passwordHasher = new PasswordHasher<UserAccount>();
        var jwt = Options.Create(new JwtOptions
        {
            Issuer = "Sprint3.IntegrationTests",
            Audience = "Sprint3.IntegrationTests",
            SigningKey = "integration-test-signing-key-with-at-least-thirty-two-bytes",
            ExpirationMinutes = 10
        });
        var professorRepository = new EfRepository<Professor>(db);

        return new IntegrationServices(
            new StudentService(students),
            new ProfessorService(professors),
            new DisciplineService(disciplines),
            new SchoolClassService(classes, new EfRepository<Discipline>(db), new EfRepository<Professor>(db)),
            new EnrollmentService(enrollments, new EfRepository<Student>(db), new EfRepository<SchoolClass>(db)),
            new GradeService(grades, enrollments, professorRepository),
            new StudentAverageService(students, grades, Options.Create(new AcademicOptions { PassingScore = passingScore })),
            new AuthService(accounts, professorRepository, passwordHasher, new JwtTokenService(jwt)));
    }
}
