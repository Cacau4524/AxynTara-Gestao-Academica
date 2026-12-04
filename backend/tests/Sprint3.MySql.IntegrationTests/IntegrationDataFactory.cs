using System.Globalization;
using Sprint3.DTOs;

internal sealed class IntegrationDataFactory
{
    private readonly string suffix = Guid.NewGuid().ToString("N")[..10];

    public SaveStudentRequest Student(string label = "aluno") => new()
    {
        FullName = $"Aluno integração {label} {suffix}",
        Email = $"{label}.{suffix}@example.test",
        Cpf = NewCpf(),
        EnrollmentNumber = $"INT-{label}-{suffix}".ToUpperInvariant(),
        IsActive = true
    };

    public SaveProfessorRequest Professor(string label = "docente") => new()
    {
        FullName = $"Professor integração {label} {suffix}",
        Email = $"{label}.{suffix}@example.test",
        Cpf = NewCpf(),
        StaffNumber = $"PROF-{label}-{suffix}".ToUpperInvariant(),
        IsActive = true
    };

    public SaveDisciplineRequest Discipline(string label = "disciplina") => new()
    {
        Name = $"Integração {label} {suffix}",
        Code = $"IT{suffix[..6]}".ToUpperInvariant(),
        Description = "Registro efêmero do teste de integração."
    };

    public SaveSchoolClassRequest SchoolClass(int disciplineId, int professorId, string label = "turma") => new()
    {
        Name = $"Turma {label} {suffix}",
        AcademicYear = DateTime.UtcNow.Year,
        DisciplineId = disciplineId,
        ProfessorId = professorId,
        IsActive = true
    };

    public SaveEnrollmentRequest Enrollment(int studentId, int schoolClassId) => new()
    {
        StudentId = studentId,
        SchoolClassId = schoolClassId
    };

    public SaveGradeRequest Grade(int enrollmentId, string assessment = "Prova integração", decimal value = 8m) => new()
    {
        EnrollmentId = enrollmentId,
        AssessmentName = $"{assessment} {suffix}",
        Value = value
    };

    private static string NewCpf()
    {
        string baseDigits;
        do
        {
            baseDigits = Random.Shared.NextInt64(0, 1_000_000_000).ToString("D9", CultureInfo.InvariantCulture);
        } while (baseDigits.Distinct().Count() == 1);

        var first = CheckDigit(baseDigits, 10);
        var second = CheckDigit(baseDigits + first, 11);
        return baseDigits + first + second;
    }

    private static int CheckDigit(string digits, int weight)
    {
        var sum = digits.Select((digit, index) => (digit - '0') * (weight - index)).Sum();
        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
