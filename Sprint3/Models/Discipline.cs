namespace Sprint3.Models;

public sealed class Discipline
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Code { get; set; }
    public string? Description { get; set; }
    public ICollection<SchoolClass> Classes { get; set; } = new List<SchoolClass>();
}
