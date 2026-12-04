namespace Sprint3.Models;

public sealed class Grade
{
    public int Id { get; set; }
    public int EnrollmentId { get; set; }
    public Enrollment? Enrollment { get; set; }
    public int? ProfessorId { get; set; }
    public Professor? Professor { get; set; }
    public required string AssessmentName { get; set; }
    public decimal Value { get; set; }
    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;
}
