namespace Sprint3.Models;

public sealed class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public int SchoolClassId { get; set; }
    public SchoolClass? SchoolClass { get; set; }
    public DateTime EnrolledAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
