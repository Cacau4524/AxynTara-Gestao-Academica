using System.ComponentModel.DataAnnotations;
using Sprint3.Validation;

namespace Sprint3.DTOs;

public sealed class SaveStudentRequest
{
    [Required, StringLength(160, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, Cpf]
    public string Cpf { get; set; } = string.Empty;

    [Required, StringLength(32, MinimumLength = 2)]
    public string EnrollmentNumber { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public sealed record StudentResponse(
    int Id,
    string FullName,
    string Email,
    string Cpf,
    string EnrollmentNumber,
    bool IsActive,
    DateTime CreatedAtUtc);

public sealed class SaveProfessorRequest
{
    [Required, StringLength(160, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, Cpf]
    public string Cpf { get; set; } = string.Empty;

    [Required, StringLength(32, MinimumLength = 2)]
    public string StaffNumber { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public sealed record ProfessorResponse(
    int Id,
    string FullName,
    string Email,
    string Cpf,
    string StaffNumber,
    bool IsActive,
    DateTime CreatedAtUtc);

public sealed class SaveDisciplineRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(20, MinimumLength = 2)]
    public string Code { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public sealed record DisciplineResponse(int Id, string Name, string Code, string? Description);

public sealed class SaveSchoolClassRequest
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(2000, 2100)]
    public int AcademicYear { get; set; }

    [Range(1, int.MaxValue)]
    public int DisciplineId { get; set; }

    [Range(1, int.MaxValue)]
    public int ProfessorId { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed record SchoolClassResponse(
    int Id,
    string Name,
    int AcademicYear,
    int DisciplineId,
    string DisciplineName,
    int ProfessorId,
    string ProfessorName,
    bool IsActive);

public sealed class SaveEnrollmentRequest
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int SchoolClassId { get; set; }
}

public sealed record EnrollmentResponse(
    int Id,
    int StudentId,
    string StudentName,
    int SchoolClassId,
    string SchoolClassName,
    int AcademicYear,
    string DisciplineName,
    DateTime EnrolledAtUtc);

public sealed class SaveGradeRequest
{
    [Range(1, int.MaxValue)]
    public int EnrollmentId { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string AssessmentName { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "10")]
    public decimal Value { get; set; }
}

public sealed record GradeResponse(
    int Id,
    int EnrollmentId,
    int StudentId,
    string StudentName,
    int SchoolClassId,
    string SchoolClassName,
    string DisciplineName,
    int? ProfessorId,
    string AssessmentName,
    decimal Value,
    DateTime RecordedAtUtc);

public sealed record StudentAverageResponse(
    int StudentId,
    string StudentName,
    int AssessmentCount,
    decimal? AverageScore,
    decimal PassingScore,
    string Result);
