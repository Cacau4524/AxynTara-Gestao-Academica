using Microsoft.Extensions.Options;
using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Repositories;

namespace Sprint3.Services;

public interface IStudentService
{
    Task<IReadOnlyList<StudentResponse>> GetAllAsync(int? professorId, CancellationToken cancellationToken);
    Task<StudentResponse> GetAsync(int id, int? professorId, CancellationToken cancellationToken);
    Task<StudentResponse> CreateAsync(SaveStudentRequest request, CancellationToken cancellationToken);
    Task<StudentResponse> UpdateAsync(int id, SaveStudentRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}

public sealed class StudentService(IStudentRepository students) : IStudentService
{
    public async Task<IReadOnlyList<StudentResponse>> GetAllAsync(int? professorId, CancellationToken cancellationToken) =>
        (await students.ListVisibleAsync(professorId, cancellationToken))
            .OrderBy(student => student.FullName)
            .Select(student => Map(student, professorId is null))
            .ToArray();

    public async Task<StudentResponse> GetAsync(int id, int? professorId, CancellationToken cancellationToken) =>
        Map(await students.GetVisibleByIdAsync(id, professorId, cancellationToken)
            ?? throw DomainException.NotFound($"Aluno {id} não encontrado."), professorId is null);

    public async Task<StudentResponse> CreateAsync(SaveStudentRequest request, CancellationToken cancellationToken)
    {
        var student = new Student
        {
            FullName = ValueNormalization.Text(request.FullName),
            Email = ValueNormalization.Email(request.Email),
            Cpf = ValueNormalization.Cpf(request.Cpf),
            EnrollmentNumber = ValueNormalization.Identifier(request.EnrollmentNumber),
            IsActive = request.IsActive
        };

        await EnsureNoConflictAsync(student, null, cancellationToken);
        students.Add(student);
        await students.SaveChangesAsync(cancellationToken);
        return Map(student);
    }

    public async Task<StudentResponse> UpdateAsync(int id, SaveStudentRequest request, CancellationToken cancellationToken)
    {
        var student = await FindAsync(id, cancellationToken);
        student.FullName = ValueNormalization.Text(request.FullName);
        student.Email = ValueNormalization.Email(request.Email);
        student.Cpf = ValueNormalization.Cpf(request.Cpf);
        student.EnrollmentNumber = ValueNormalization.Identifier(request.EnrollmentNumber);
        student.IsActive = request.IsActive;

        await EnsureNoConflictAsync(student, id, cancellationToken);
        await students.SaveChangesAsync(cancellationToken);
        return Map(student);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var student = await FindAsync(id, cancellationToken);
        if (await students.HasEnrollmentsAsync(id, cancellationToken))
            throw DomainException.Conflict("O aluno possui matrículas e não pode ser excluído. Inative-o para preservar o histórico acadêmico.");

        students.Remove(student);
        await students.SaveChangesAsync(cancellationToken);
    }

    private async Task<Student> FindAsync(int id, CancellationToken cancellationToken) =>
        await students.GetByIdAsync(id, cancellationToken)
        ?? throw DomainException.NotFound($"Aluno {id} não encontrado.");

    private async Task EnsureNoConflictAsync(Student student, int? excludingId, CancellationToken cancellationToken)
    {
        if (await students.HasIdentityConflictAsync(student.Email, student.Cpf, student.EnrollmentNumber, excludingId, cancellationToken))
            throw DomainException.Conflict("E-mail, CPF ou matrícula já cadastrado.");
    }

    private static StudentResponse Map(Student student, bool includeEmail = true) => new(
        student.Id, student.FullName, includeEmail ? student.Email : null,
        student.EnrollmentNumber, student.IsActive, student.CreatedAtUtc);
}

public interface IProfessorService
{
    Task<IReadOnlyList<ProfessorResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ProfessorResponse> GetAsync(int id, CancellationToken cancellationToken);
    Task<ProfessorResponse> CreateAsync(SaveProfessorRequest request, CancellationToken cancellationToken);
    Task<ProfessorResponse> UpdateAsync(int id, SaveProfessorRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}

public sealed class ProfessorService(IProfessorRepository professors) : IProfessorService
{
    public async Task<IReadOnlyList<ProfessorResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await professors.ListAsync(cancellationToken)).OrderBy(professor => professor.FullName).Select(Map).ToArray();

    public async Task<ProfessorResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        Map(await FindAsync(id, cancellationToken));

    public async Task<ProfessorResponse> CreateAsync(SaveProfessorRequest request, CancellationToken cancellationToken)
    {
        var professor = new Professor
        {
            FullName = ValueNormalization.Text(request.FullName),
            Email = ValueNormalization.Email(request.Email),
            Cpf = ValueNormalization.Cpf(request.Cpf),
            StaffNumber = ValueNormalization.Identifier(request.StaffNumber),
            IsActive = request.IsActive
        };

        await EnsureNoConflictAsync(professor, null, cancellationToken);
        professors.Add(professor);
        await professors.SaveChangesAsync(cancellationToken);
        return Map(professor);
    }

    public async Task<ProfessorResponse> UpdateAsync(int id, SaveProfessorRequest request, CancellationToken cancellationToken)
    {
        var professor = await FindAsync(id, cancellationToken);
        var statusChanged = professor.IsActive != request.IsActive;
        professor.FullName = ValueNormalization.Text(request.FullName);
        professor.Email = ValueNormalization.Email(request.Email);
        professor.Cpf = ValueNormalization.Cpf(request.Cpf);
        professor.StaffNumber = ValueNormalization.Identifier(request.StaffNumber);
        professor.IsActive = request.IsActive;

        await EnsureNoConflictAsync(professor, id, cancellationToken);
        if (statusChanged)
            await professors.IncrementAccountSessionVersionsAsync(id, cancellationToken);
        await professors.SaveChangesAsync(cancellationToken);
        return Map(professor);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var professor = await FindAsync(id, cancellationToken);
        if (await professors.HasClassesOrAccountAsync(id, cancellationToken))
            throw DomainException.Conflict("O professor possui turmas ou conta vinculada e não pode ser excluído. Inative-o para preservar o histórico.");

        professors.Remove(professor);
        await professors.SaveChangesAsync(cancellationToken);
    }

    private async Task<Professor> FindAsync(int id, CancellationToken cancellationToken) =>
        await professors.GetByIdAsync(id, cancellationToken)
        ?? throw DomainException.NotFound($"Professor {id} não encontrado.");

    private async Task EnsureNoConflictAsync(Professor professor, int? excludingId, CancellationToken cancellationToken)
    {
        if (await professors.HasIdentityConflictAsync(professor.Email, professor.Cpf, professor.StaffNumber, excludingId, cancellationToken))
            throw DomainException.Conflict("E-mail, CPF ou código funcional já cadastrado.");
    }

    private static ProfessorResponse Map(Professor professor) => new(
        professor.Id, professor.FullName, professor.Email,
        professor.StaffNumber, professor.IsActive, professor.CreatedAtUtc);
}

public interface IDisciplineService
{
    Task<IReadOnlyList<DisciplineResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<DisciplineResponse> GetAsync(int id, CancellationToken cancellationToken);
    Task<DisciplineResponse> CreateAsync(SaveDisciplineRequest request, CancellationToken cancellationToken);
    Task<DisciplineResponse> UpdateAsync(int id, SaveDisciplineRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}

public sealed class DisciplineService(IDisciplineRepository disciplines) : IDisciplineService
{
    public async Task<IReadOnlyList<DisciplineResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await disciplines.ListAsync(cancellationToken)).OrderBy(discipline => discipline.Name).Select(Map).ToArray();

    public async Task<DisciplineResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        Map(await FindAsync(id, cancellationToken));

    public async Task<DisciplineResponse> CreateAsync(SaveDisciplineRequest request, CancellationToken cancellationToken)
    {
        var discipline = new Discipline
        {
            Name = ValueNormalization.Text(request.Name),
            Code = ValueNormalization.Identifier(request.Code),
            Description = NormalizeDescription(request.Description)
        };
        await EnsureNoConflictAsync(discipline, null, cancellationToken);
        disciplines.Add(discipline);
        await disciplines.SaveChangesAsync(cancellationToken);
        return Map(discipline);
    }

    public async Task<DisciplineResponse> UpdateAsync(int id, SaveDisciplineRequest request, CancellationToken cancellationToken)
    {
        var discipline = await FindAsync(id, cancellationToken);
        discipline.Name = ValueNormalization.Text(request.Name);
        discipline.Code = ValueNormalization.Identifier(request.Code);
        discipline.Description = NormalizeDescription(request.Description);
        await EnsureNoConflictAsync(discipline, id, cancellationToken);
        await disciplines.SaveChangesAsync(cancellationToken);
        return Map(discipline);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var discipline = await FindAsync(id, cancellationToken);
        if (await disciplines.IsInUseAsync(id, cancellationToken))
            throw DomainException.Conflict("A disciplina está vinculada a turmas e não pode ser excluída.");
        disciplines.Remove(discipline);
        await disciplines.SaveChangesAsync(cancellationToken);
    }

    private async Task<Discipline> FindAsync(int id, CancellationToken cancellationToken) =>
        await disciplines.GetByIdAsync(id, cancellationToken)
        ?? throw DomainException.NotFound($"Disciplina {id} não encontrada.");

    private async Task EnsureNoConflictAsync(Discipline discipline, int? excludingId, CancellationToken cancellationToken)
    {
        if (await disciplines.HasConflictAsync(discipline.Name, discipline.Code, excludingId, cancellationToken))
            throw DomainException.Conflict("Já existe uma disciplina com esse nome ou código.");
    }

    private static string? NormalizeDescription(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static DisciplineResponse Map(Discipline discipline) => new(discipline.Id, discipline.Name, discipline.Code, discipline.Description);
}

public interface ISchoolClassService
{
    Task<IReadOnlyList<SchoolClassResponse>> GetAllAsync(int? professorId, CancellationToken cancellationToken);
    Task<SchoolClassResponse> GetAsync(int id, int? professorId, CancellationToken cancellationToken);
    Task<SchoolClassResponse> CreateAsync(SaveSchoolClassRequest request, CancellationToken cancellationToken);
    Task<SchoolClassResponse> UpdateAsync(int id, SaveSchoolClassRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}

public sealed class SchoolClassService(
    ISchoolClassRepository classes,
    IRepository<Discipline> disciplines,
    IRepository<Professor> professors) : ISchoolClassService
{
    public async Task<IReadOnlyList<SchoolClassResponse>> GetAllAsync(int? professorId, CancellationToken cancellationToken) =>
        (await classes.ListDetailedAsync(cancellationToken, professorId)).Select(Map).ToArray();

    public async Task<SchoolClassResponse> GetAsync(int id, int? professorId, CancellationToken cancellationToken) =>
        Map(await classes.GetDetailedByIdAsync(id, cancellationToken, professorId)
            ?? throw DomainException.NotFound($"Turma {id} não encontrada."));

    public async Task<SchoolClassResponse> CreateAsync(SaveSchoolClassRequest request, CancellationToken cancellationToken)
    {
        var (discipline, professor) = await ValidateReferencesAsync(request, cancellationToken);
        var schoolClass = new SchoolClass
        {
            Name = ValueNormalization.Text(request.Name),
            AcademicYear = request.AcademicYear,
            DisciplineId = discipline.Id,
            ProfessorId = professor.Id,
            IsActive = request.IsActive
        };
        await EnsureNoConflictAsync(schoolClass, null, cancellationToken);
        classes.Add(schoolClass);
        await classes.SaveChangesAsync(cancellationToken);
        return Map(await classes.GetDetailedByIdAsync(schoolClass.Id, cancellationToken) ?? schoolClass);
    }

    public async Task<SchoolClassResponse> UpdateAsync(int id, SaveSchoolClassRequest request, CancellationToken cancellationToken)
    {
        var schoolClass = await classes.GetByIdAsync(id, cancellationToken)
            ?? throw DomainException.NotFound($"Turma {id} não encontrada.");
        var (discipline, professor) = await ValidateReferencesAsync(request, cancellationToken);
        schoolClass.Name = ValueNormalization.Text(request.Name);
        schoolClass.AcademicYear = request.AcademicYear;
        schoolClass.DisciplineId = discipline.Id;
        schoolClass.ProfessorId = professor.Id;
        schoolClass.IsActive = request.IsActive;
        await EnsureNoConflictAsync(schoolClass, id, cancellationToken);
        await classes.SaveChangesAsync(cancellationToken);
        return Map(await classes.GetDetailedByIdAsync(id, cancellationToken) ?? schoolClass);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var schoolClass = await classes.GetByIdAsync(id, cancellationToken)
            ?? throw DomainException.NotFound($"Turma {id} não encontrada.");
        if (await classes.HasEnrollmentsAsync(id, cancellationToken))
            throw DomainException.Conflict("A turma possui matrículas e não pode ser excluída. Inative-a para preservar o histórico.");
        classes.Remove(schoolClass);
        await classes.SaveChangesAsync(cancellationToken);
    }

    private async Task<SchoolClass> FindAsync(int id, CancellationToken cancellationToken) =>
        await classes.GetDetailedByIdAsync(id, cancellationToken)
        ?? throw DomainException.NotFound($"Turma {id} não encontrada.");

    private async Task<(Discipline Discipline, Professor Professor)> ValidateReferencesAsync(SaveSchoolClassRequest request, CancellationToken cancellationToken)
    {
        var discipline = await disciplines.GetByIdAsync(request.DisciplineId, cancellationToken)
            ?? throw DomainException.NotFound($"Disciplina {request.DisciplineId} não encontrada.");
        var professor = await professors.GetByIdAsync(request.ProfessorId, cancellationToken)
            ?? throw DomainException.NotFound($"Professor {request.ProfessorId} não encontrado.");
        if (!professor.IsActive)
            throw DomainException.Conflict("Não é possível atribuir uma turma a um professor inativo.");
        return (discipline, professor);
    }

    private async Task EnsureNoConflictAsync(SchoolClass schoolClass, int? excludingId, CancellationToken cancellationToken)
    {
        if (await classes.HasConflictAsync(schoolClass.Name, schoolClass.AcademicYear, schoolClass.DisciplineId, excludingId, cancellationToken))
            throw DomainException.Conflict("Já existe uma turma com esse nome, ano e disciplina.");
    }

    private static SchoolClassResponse Map(SchoolClass schoolClass) => new(
        schoolClass.Id,
        schoolClass.Name,
        schoolClass.AcademicYear,
        schoolClass.DisciplineId,
        schoolClass.Discipline?.Name ?? string.Empty,
        schoolClass.ProfessorId,
        schoolClass.Professor?.FullName ?? string.Empty,
        schoolClass.IsActive);
}

public interface IEnrollmentService
{
    Task<IReadOnlyList<EnrollmentResponse>> GetAllAsync(int? schoolClassId, int? professorId, CancellationToken cancellationToken);
    Task<EnrollmentResponse> CreateAsync(SaveEnrollmentRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}

public sealed class EnrollmentService(
    IEnrollmentRepository enrollments,
    IRepository<Student> students,
    IRepository<SchoolClass> classes) : IEnrollmentService
{
    public async Task<IReadOnlyList<EnrollmentResponse>> GetAllAsync(int? schoolClassId, int? professorId, CancellationToken cancellationToken) =>
        (await enrollments.ListDetailedAsync(schoolClassId, cancellationToken, professorId)).Select(Map).ToArray();

    public async Task<EnrollmentResponse> CreateAsync(SaveEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var student = await students.GetByIdAsync(request.StudentId, cancellationToken)
            ?? throw DomainException.NotFound($"Aluno {request.StudentId} não encontrado.");
        var schoolClass = await classes.GetByIdAsync(request.SchoolClassId, cancellationToken)
            ?? throw DomainException.NotFound($"Turma {request.SchoolClassId} não encontrada.");
        if (!student.IsActive)
            throw DomainException.Conflict("Não é possível matricular um aluno inativo.");
        if (!schoolClass.IsActive)
            throw DomainException.Conflict("Não é possível matricular aluno em uma turma inativa.");
        if (await enrollments.ExistsAsync(student.Id, schoolClass.Id, cancellationToken: cancellationToken))
            throw DomainException.Conflict("O aluno já está matriculado nesta turma.");

        var enrollment = new Enrollment { StudentId = student.Id, SchoolClassId = schoolClass.Id };
        enrollments.Add(enrollment);
        await enrollments.SaveChangesAsync(cancellationToken);
        var detailed = await enrollments.GetDetailedByIdAsync(enrollment.Id, cancellationToken)
            ?? throw new InvalidOperationException("A matrícula salva não foi encontrada.");
        return Map(detailed);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var enrollment = await enrollments.GetByIdAsync(id, cancellationToken)
            ?? throw DomainException.NotFound($"Matrícula {id} não encontrada.");
        if (await enrollments.HasGradesAsync(id, cancellationToken))
            throw DomainException.Conflict("A matrícula possui notas e não pode ser excluída.");
        enrollments.Remove(enrollment);
        await enrollments.SaveChangesAsync(cancellationToken);
    }

    private static EnrollmentResponse Map(Enrollment enrollment) => new(
        enrollment.Id,
        enrollment.StudentId,
        enrollment.Student?.FullName ?? string.Empty,
        enrollment.SchoolClassId,
        enrollment.SchoolClass?.Name ?? string.Empty,
        enrollment.SchoolClass?.AcademicYear ?? 0,
        enrollment.SchoolClass?.Discipline?.Name ?? string.Empty,
        enrollment.EnrolledAtUtc);
}

public interface IGradeService
{
    Task<IReadOnlyList<GradeResponse>> GetAllAsync(int? studentId, int? professorId, CancellationToken cancellationToken);
    Task<GradeResponse> CreateAsync(SaveGradeRequest request, int? professorId, CancellationToken cancellationToken);
    Task<GradeResponse> UpdateAsync(int id, SaveGradeRequest request, int? professorId, CancellationToken cancellationToken);
    Task DeleteAsync(int id, int? professorId, CancellationToken cancellationToken);
}

public sealed class GradeService(
    IGradeRepository grades,
    IEnrollmentRepository enrollments,
    IRepository<Professor> professors) : IGradeService
{
    public async Task<IReadOnlyList<GradeResponse>> GetAllAsync(int? studentId, int? professorId, CancellationToken cancellationToken) =>
        (await grades.ListDetailedAsync(studentId, cancellationToken, professorId)).Select(Map).ToArray();

    public async Task<GradeResponse> CreateAsync(SaveGradeRequest request, int? professorId, CancellationToken cancellationToken)
    {
        var enrollment = await FindEnrollmentAsync(request.EnrollmentId, cancellationToken);
        await EnsureCanRecordAsync(enrollment, professorId, cancellationToken);
        var assessmentName = ValueNormalization.Text(request.AssessmentName);
        if (await grades.HasAssessmentConflictAsync(enrollment.Id, assessmentName, cancellationToken: cancellationToken))
            throw DomainException.Conflict("Já existe uma nota com este nome para a matrícula.");

        var grade = new Grade
        {
            EnrollmentId = enrollment.Id,
            ProfessorId = professorId,
            AssessmentName = assessmentName,
            Value = request.Value
        };
        grades.Add(grade);
        await grades.SaveChangesAsync(cancellationToken);
        var detailed = await grades.GetDetailedByIdAsync(grade.Id, cancellationToken)
            ?? throw new InvalidOperationException("A nota salva não foi encontrada.");
        return Map(detailed);
    }

    public async Task<GradeResponse> UpdateAsync(int id, SaveGradeRequest request, int? professorId, CancellationToken cancellationToken)
    {
        var grade = await grades.GetDetailedByIdAsync(id, cancellationToken)
            ?? throw DomainException.NotFound($"Nota {id} não encontrada.");
        EnsureProfessorOwnsEnrollment(grade.Enrollment!, professorId);
        var enrollment = await FindEnrollmentAsync(request.EnrollmentId, cancellationToken);
        await EnsureCanRecordAsync(enrollment, professorId, cancellationToken);
        var assessmentName = ValueNormalization.Text(request.AssessmentName);
        if (await grades.HasAssessmentConflictAsync(enrollment.Id, assessmentName, id, cancellationToken))
            throw DomainException.Conflict("Já existe uma nota com este nome para a matrícula.");

        grade.EnrollmentId = enrollment.Id;
        grade.ProfessorId = professorId;
        grade.AssessmentName = assessmentName;
        grade.Value = request.Value;
        await grades.SaveChangesAsync(cancellationToken);
        var detailed = await grades.GetDetailedByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException("A nota atualizada não foi encontrada.");
        return Map(detailed);
    }

    public async Task DeleteAsync(int id, int? professorId, CancellationToken cancellationToken)
    {
        var grade = await grades.GetDetailedByIdAsync(id, cancellationToken)
            ?? throw DomainException.NotFound($"Nota {id} não encontrada.");
        await EnsureCanRecordAsync(grade.Enrollment!, professorId, cancellationToken);
        grades.Remove(grade);
        await grades.SaveChangesAsync(cancellationToken);
    }

    private async Task<Enrollment> FindEnrollmentAsync(int enrollmentId, CancellationToken cancellationToken) =>
        await enrollments.GetDetailedByIdAsync(enrollmentId, cancellationToken)
        ?? throw DomainException.NotFound($"Matrícula {enrollmentId} não encontrada.");

    private async Task EnsureCanRecordAsync(Enrollment enrollment, int? professorId, CancellationToken cancellationToken)
    {
        EnsureProfessorOwnsEnrollment(enrollment, professorId);

        if (professorId.HasValue)
        {
            var professor = await professors.GetByIdAsync(professorId.Value, cancellationToken);
            if (professor is null || !professor.IsActive)
                throw new DomainException(StatusCodes.Status403Forbidden, "A conta do professor está inativa ou não possui vínculo válido.");
        }

        if (enrollment.Student is { IsActive: false } || enrollment.SchoolClass is { IsActive: false })
            throw DomainException.Conflict("Não é possível registrar nota em matrícula de aluno ou turma inativa.");
    }

    private static void EnsureProfessorOwnsEnrollment(Enrollment enrollment, int? professorId)
    {
        if (professorId.HasValue && enrollment.SchoolClass?.ProfessorId != professorId.Value)
            throw new DomainException(StatusCodes.Status403Forbidden, "Professores só podem acessar notas de suas próprias turmas.");
    }

    private static GradeResponse Map(Grade grade) => new(
        grade.Id,
        grade.EnrollmentId,
        grade.Enrollment?.StudentId ?? 0,
        grade.Enrollment?.Student?.FullName ?? string.Empty,
        grade.Enrollment?.SchoolClassId ?? 0,
        grade.Enrollment?.SchoolClass?.Name ?? string.Empty,
        grade.Enrollment?.SchoolClass?.Discipline?.Name ?? string.Empty,
        grade.ProfessorId,
        grade.AssessmentName,
        grade.Value,
        grade.RecordedAtUtc);
}

public interface IStudentAverageService
{
    Task<StudentAverageResponse> GetAsync(int studentId, int? professorId, CancellationToken cancellationToken);
}

public sealed class StudentAverageService(
    IStudentRepository students,
    IGradeRepository grades,
    IOptions<AcademicOptions> options) : IStudentAverageService
{
    public async Task<StudentAverageResponse> GetAsync(int studentId, int? professorId, CancellationToken cancellationToken)
    {
        var student = await students.GetVisibleByIdAsync(studentId, professorId, cancellationToken)
            ?? throw DomainException.NotFound($"Aluno {studentId} não encontrado.");
        var result = GradeAverageCalculator.Calculate(
            await grades.GetValuesForStudentAsync(studentId, cancellationToken, professorId),
            options.Value.PassingScore);
        return new StudentAverageResponse(
            student.Id,
            student.FullName,
            result.AssessmentCount,
            result.AverageScore,
            options.Value.PassingScore,
            result.Result);
    }
}
