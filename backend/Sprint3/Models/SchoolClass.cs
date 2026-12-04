namespace Sprint3.Models;

public sealed class SchoolClass
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int AcademicYear { get; set; }
    public int DisciplineId { get; set; }
    public Discipline? Discipline { get; set; }
    public int ProfessorId { get; set; }
    public Professor? Professor { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
