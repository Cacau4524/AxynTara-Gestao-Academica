namespace Sprint3.Models;

public sealed class Professor : Person
{
    public required string StaffNumber { get; set; }
    public ICollection<SchoolClass> Classes { get; set; } = new List<SchoolClass>();
}
