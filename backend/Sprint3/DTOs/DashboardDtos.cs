namespace Sprint3.DTOs;

public sealed record DashboardSummaryResponse(
    int ActiveStudents,
    int? ActiveProfessors,
    int ActiveClasses,
    int Enrollments,
    int Assessments,
    decimal? AverageGrade);
