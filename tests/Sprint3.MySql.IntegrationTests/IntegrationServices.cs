using Microsoft.Extensions.Options;
using Sprint3.Data;
using Sprint3.Models;
using Sprint3.Repositories;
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
        IStudentAverageService averages)
    {
        Students = students;
        Professors = professors;
        Disciplines = disciplines;
        Classes = classes;
        Enrollments = enrollments;
        Grades = grades;
        Averages = averages;
    }

    public IStudentService Students { get; }
    public IProfessorService Professors { get; }
    public IDisciplineService Disciplines { get; }
    public ISchoolClassService Classes { get; }
    public IEnrollmentService Enrollments { get; }
    public IGradeService Grades { get; }
    public IStudentAverageService Averages { get; }

    public static IntegrationServices Create(ApplicationDbContext db, decimal passingScore = 6m)
    {
        var students = new StudentRepository(db);
        var professors = new ProfessorRepository(db);
        var disciplines = new DisciplineRepository(db);
        var classes = new SchoolClassRepository(db);
        var enrollments = new EnrollmentRepository(db);
        var grades = new GradeRepository(db);

        return new IntegrationServices(
            new StudentService(students),
            new ProfessorService(professors),
            new DisciplineService(disciplines),
            new SchoolClassService(classes, new EfRepository<Discipline>(db), new EfRepository<Professor>(db)),
            new EnrollmentService(enrollments, new EfRepository<Student>(db), new EfRepository<SchoolClass>(db)),
            new GradeService(grades, enrollments, new EfRepository<Professor>(db)),
            new StudentAverageService(students, grades, Options.Create(new AcademicOptions { PassingScore = passingScore })));
    }
}
