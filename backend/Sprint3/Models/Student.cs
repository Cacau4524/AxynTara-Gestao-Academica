namespace Sprint3.Models;

public sealed class Student : Person
{
    public required string EnrollmentNumber { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
