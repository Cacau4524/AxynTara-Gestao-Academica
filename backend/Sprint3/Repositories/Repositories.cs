using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.Models;

namespace Sprint3.Repositories;

public interface IRepository<TEntity> where TEntity : class
{
    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default);
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    void Add(TEntity entity);
    void Remove(TEntity entity);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public class EfRepository<TEntity>(ApplicationDbContext context) : IRepository<TEntity> where TEntity : class
{
    protected ApplicationDbContext Context { get; } = context;

    public virtual async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default) =>
        await Context.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);

    public virtual Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Context.Set<TEntity>().FindAsync([id], cancellationToken).AsTask();

    public void Add(TEntity entity) => Context.Set<TEntity>().Add(entity);

    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        Context.SaveChangesAsync(cancellationToken);
}

public interface IStudentRepository : IRepository<Student>
{
    Task<IReadOnlyList<Student>> ListVisibleAsync(int? professorId, CancellationToken cancellationToken = default);
    Task<Student?> GetVisibleByIdAsync(int id, int? professorId, CancellationToken cancellationToken = default);
    Task<bool> HasIdentityConflictAsync(string email, string cpf, string enrollmentNumber, int? excludingId = null, CancellationToken cancellationToken = default);
    Task<bool> HasEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default);
}

public sealed class StudentRepository(ApplicationDbContext context) : EfRepository<Student>(context), IStudentRepository
{
    public async Task<IReadOnlyList<Student>> ListVisibleAsync(int? professorId, CancellationToken cancellationToken = default)
    {
        var query = Context.Students.AsNoTracking().AsQueryable();
        if (professorId.HasValue)
            query = query.Where(student => student.Enrollments.Any(enrollment => enrollment.SchoolClass!.ProfessorId == professorId.Value));

        return await query.ToListAsync(cancellationToken);
    }

    public Task<Student?> GetVisibleByIdAsync(int id, int? professorId, CancellationToken cancellationToken = default)
    {
        var query = Context.Students.AsNoTracking().AsQueryable();
        if (professorId.HasValue)
            query = query.Where(student => student.Enrollments.Any(enrollment => enrollment.SchoolClass!.ProfessorId == professorId.Value));

        return query.FirstOrDefaultAsync(student => student.Id == id, cancellationToken);
    }

    public async Task<bool> HasIdentityConflictAsync(string email, string cpf, string enrollmentNumber, int? excludingId = null, CancellationToken cancellationToken = default) =>
        await Context.People.AnyAsync(person => person.Id != excludingId && (person.Email == email || person.Cpf == cpf), cancellationToken)
        || await Context.Students.AnyAsync(student => student.Id != excludingId && student.EnrollmentNumber == enrollmentNumber, cancellationToken);

    public Task<bool> HasEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default) =>
        Context.Enrollments.AnyAsync(enrollment => enrollment.StudentId == studentId, cancellationToken);
}

public interface IProfessorRepository : IRepository<Professor>
{
    Task<bool> HasIdentityConflictAsync(string email, string cpf, string staffNumber, int? excludingId = null, CancellationToken cancellationToken = default);
    Task<bool> HasClassesOrAccountAsync(int professorId, CancellationToken cancellationToken = default);
    Task IncrementAccountSessionVersionsAsync(int professorId, CancellationToken cancellationToken = default);
}

public sealed class ProfessorRepository(ApplicationDbContext context) : EfRepository<Professor>(context), IProfessorRepository
{
    public async Task<bool> HasIdentityConflictAsync(string email, string cpf, string staffNumber, int? excludingId = null, CancellationToken cancellationToken = default) =>
        await Context.People.AnyAsync(person => person.Id != excludingId && (person.Email == email || person.Cpf == cpf), cancellationToken)
        || await Context.Professors.AnyAsync(professor => professor.Id != excludingId && professor.StaffNumber == staffNumber, cancellationToken);

    public async Task<bool> HasClassesOrAccountAsync(int professorId, CancellationToken cancellationToken = default) =>
        await Context.Classes.AnyAsync(schoolClass => schoolClass.ProfessorId == professorId, cancellationToken)
        || await Context.UserAccounts.AnyAsync(account => account.ProfessorId == professorId, cancellationToken);

    public async Task IncrementAccountSessionVersionsAsync(int professorId, CancellationToken cancellationToken = default)
    {
        var accounts = await Context.UserAccounts
            .Where(account => account.ProfessorId == professorId)
            .ToListAsync(cancellationToken);
        foreach (var account in accounts)
            account.SessionVersion++;
    }
}

public interface IDisciplineRepository : IRepository<Discipline>
{
    Task<bool> HasConflictAsync(string name, string code, int? excludingId = null, CancellationToken cancellationToken = default);
    Task<bool> IsInUseAsync(int disciplineId, CancellationToken cancellationToken = default);
}

public sealed class DisciplineRepository(ApplicationDbContext context) : EfRepository<Discipline>(context), IDisciplineRepository
{
    public Task<bool> HasConflictAsync(string name, string code, int? excludingId = null, CancellationToken cancellationToken = default) =>
        Context.Disciplines.AnyAsync(discipline => discipline.Id != excludingId && (discipline.Name == name || discipline.Code == code), cancellationToken);

    public Task<bool> IsInUseAsync(int disciplineId, CancellationToken cancellationToken = default) =>
        Context.Classes.AnyAsync(schoolClass => schoolClass.DisciplineId == disciplineId, cancellationToken);
}

public interface ISchoolClassRepository : IRepository<SchoolClass>
{
    Task<IReadOnlyList<SchoolClass>> ListDetailedAsync(CancellationToken cancellationToken = default, int? professorId = null);
    Task<SchoolClass?> GetDetailedByIdAsync(int id, CancellationToken cancellationToken = default, int? professorId = null);
    Task<bool> HasConflictAsync(string name, int academicYear, int disciplineId, int? excludingId = null, CancellationToken cancellationToken = default);
    Task<bool> HasEnrollmentsAsync(int schoolClassId, CancellationToken cancellationToken = default);
}

public sealed class SchoolClassRepository(ApplicationDbContext context) : EfRepository<SchoolClass>(context), ISchoolClassRepository
{
    public async Task<IReadOnlyList<SchoolClass>> ListDetailedAsync(CancellationToken cancellationToken = default, int? professorId = null)
    {
        var query = Context.Classes.AsNoTracking()
            .Include(schoolClass => schoolClass.Discipline)
            .Include(schoolClass => schoolClass.Professor)
            .AsQueryable();

        if (professorId.HasValue)
            query = query.Where(schoolClass => schoolClass.ProfessorId == professorId.Value);

        return await query
            .OrderBy(schoolClass => schoolClass.AcademicYear)
            .ThenBy(schoolClass => schoolClass.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<SchoolClass?> GetDetailedByIdAsync(int id, CancellationToken cancellationToken = default, int? professorId = null) =>
        Context.Classes
            .Include(schoolClass => schoolClass.Discipline)
            .Include(schoolClass => schoolClass.Professor)
            .FirstOrDefaultAsync(schoolClass => schoolClass.Id == id
                && (!professorId.HasValue || schoolClass.ProfessorId == professorId.Value), cancellationToken);

    public Task<bool> HasConflictAsync(string name, int academicYear, int disciplineId, int? excludingId = null, CancellationToken cancellationToken = default) =>
        Context.Classes.AnyAsync(schoolClass => schoolClass.Id != excludingId
            && schoolClass.Name == name
            && schoolClass.AcademicYear == academicYear
            && schoolClass.DisciplineId == disciplineId, cancellationToken);

    public Task<bool> HasEnrollmentsAsync(int schoolClassId, CancellationToken cancellationToken = default) =>
        Context.Enrollments.AnyAsync(enrollment => enrollment.SchoolClassId == schoolClassId, cancellationToken);
}

public interface IEnrollmentRepository : IRepository<Enrollment>
{
    Task<IReadOnlyList<Enrollment>> ListDetailedAsync(int? schoolClassId = null, CancellationToken cancellationToken = default, int? professorId = null);
    Task<Enrollment?> GetDetailedByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int studentId, int schoolClassId, int? excludingId = null, CancellationToken cancellationToken = default);
    Task<bool> HasGradesAsync(int enrollmentId, CancellationToken cancellationToken = default);
}

public sealed class EnrollmentRepository(ApplicationDbContext context) : EfRepository<Enrollment>(context), IEnrollmentRepository
{
    public async Task<IReadOnlyList<Enrollment>> ListDetailedAsync(int? schoolClassId = null, CancellationToken cancellationToken = default, int? professorId = null)
    {
        var query = Context.Enrollments.AsNoTracking()
            .Include(enrollment => enrollment.Student)
            .Include(enrollment => enrollment.SchoolClass!)
                .ThenInclude(schoolClass => schoolClass.Discipline)
            .AsQueryable();

        if (schoolClassId.HasValue)
            query = query.Where(enrollment => enrollment.SchoolClassId == schoolClassId.Value);
        if (professorId.HasValue)
            query = query.Where(enrollment => enrollment.SchoolClass!.ProfessorId == professorId.Value);

        return await query.OrderBy(enrollment => enrollment.Student!.FullName).ToListAsync(cancellationToken);
    }

    public Task<Enrollment?> GetDetailedByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Context.Enrollments
            .Include(enrollment => enrollment.Student)
            .Include(enrollment => enrollment.SchoolClass!)
                .ThenInclude(schoolClass => schoolClass.Discipline)
            .FirstOrDefaultAsync(enrollment => enrollment.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(int studentId, int schoolClassId, int? excludingId = null, CancellationToken cancellationToken = default) =>
        Context.Enrollments.AnyAsync(enrollment => enrollment.StudentId == studentId
            && enrollment.SchoolClassId == schoolClassId
            && enrollment.Id != excludingId, cancellationToken);

    public Task<bool> HasGradesAsync(int enrollmentId, CancellationToken cancellationToken = default) =>
        Context.Grades.AnyAsync(grade => grade.EnrollmentId == enrollmentId, cancellationToken);
}

public interface IGradeRepository : IRepository<Grade>
{
    Task<IReadOnlyList<Grade>> ListDetailedAsync(int? studentId = null, CancellationToken cancellationToken = default, int? professorId = null);
    Task<Grade?> GetDetailedByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> HasAssessmentConflictAsync(int enrollmentId, string assessmentName, int? excludingId = null, CancellationToken cancellationToken = default);
    Task<List<decimal>> GetValuesForStudentAsync(int studentId, CancellationToken cancellationToken = default, int? professorId = null);
}

public sealed class GradeRepository(ApplicationDbContext context) : EfRepository<Grade>(context), IGradeRepository
{
    private IQueryable<Grade> DetailedQuery() => Context.Grades
        .Include(grade => grade.Professor)
        .Include(grade => grade.Enrollment!)
            .ThenInclude(enrollment => enrollment.Student)
        .Include(grade => grade.Enrollment!)
            .ThenInclude(enrollment => enrollment.SchoolClass!)
                .ThenInclude(schoolClass => schoolClass.Discipline);

    public async Task<IReadOnlyList<Grade>> ListDetailedAsync(int? studentId = null, CancellationToken cancellationToken = default, int? professorId = null)
    {
        var query = DetailedQuery().AsNoTracking();
        if (studentId.HasValue)
            query = query.Where(grade => grade.Enrollment!.StudentId == studentId.Value);
        if (professorId.HasValue)
            query = query.Where(grade => grade.Enrollment!.SchoolClass!.ProfessorId == professorId.Value);

        return await query.OrderByDescending(grade => grade.RecordedAtUtc).ToListAsync(cancellationToken);
    }

    public Task<Grade?> GetDetailedByIdAsync(int id, CancellationToken cancellationToken = default) =>
        DetailedQuery().FirstOrDefaultAsync(grade => grade.Id == id, cancellationToken);

    public Task<bool> HasAssessmentConflictAsync(int enrollmentId, string assessmentName, int? excludingId = null, CancellationToken cancellationToken = default) =>
        Context.Grades.AnyAsync(grade => grade.EnrollmentId == enrollmentId
            && grade.AssessmentName == assessmentName
            && grade.Id != excludingId, cancellationToken);

    public Task<List<decimal>> GetValuesForStudentAsync(int studentId, CancellationToken cancellationToken = default, int? professorId = null)
    {
        var query = Context.Grades.AsNoTracking()
            .Where(grade => grade.Enrollment!.StudentId == studentId);
        if (professorId.HasValue)
            query = query.Where(grade => grade.Enrollment!.SchoolClass!.ProfessorId == professorId.Value);

        return query
            .Select(grade => grade.Value)
            .ToListAsync(cancellationToken);
    }
}

public interface IUserAccountRepository
{
    Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserAccount>> GetProfessorAccountsAsync(CancellationToken cancellationToken = default);
    Task<UserAccount?> GetProfessorAccountByIdAsync(int accountId, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ProfessorHasAccountAsync(int professorId, CancellationToken cancellationToken = default);
    Task AddAsync(UserAccount account, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public sealed class UserAccountRepository(ApplicationDbContext context) : IUserAccountRepository
{
    public Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        context.UserAccounts.FirstOrDefaultAsync(account => account.Email == email, cancellationToken);

    public async Task<IReadOnlyList<UserAccount>> GetProfessorAccountsAsync(CancellationToken cancellationToken = default) =>
        await context.UserAccounts
            .AsNoTracking()
            .Include(account => account.Professor)
            .Where(account => account.ProfessorId.HasValue)
            .OrderBy(account => account.Professor!.FullName)
            .ToListAsync(cancellationToken);

    public Task<UserAccount?> GetProfessorAccountByIdAsync(int accountId, CancellationToken cancellationToken = default) =>
        context.UserAccounts
            .Include(account => account.Professor)
            .FirstOrDefaultAsync(account => account.Id == accountId && account.ProfessorId.HasValue, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) =>
        context.UserAccounts.AnyAsync(account => account.Email == email, cancellationToken);

    public Task<bool> ProfessorHasAccountAsync(int professorId, CancellationToken cancellationToken = default) =>
        context.UserAccounts.AnyAsync(account => account.ProfessorId == professorId, cancellationToken);

    public Task AddAsync(UserAccount account, CancellationToken cancellationToken = default) =>
        context.UserAccounts.AddAsync(account, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
