using System.ComponentModel.DataAnnotations;

namespace Sprint3.Services;

public sealed class AcademicOptions
{
    [Range(typeof(decimal), "0", "10")]
    public decimal PassingScore { get; set; } = 6m;
}

public sealed record AcademicResult(int AssessmentCount, decimal? AverageScore, string Result);

public static class GradeAverageCalculator
{
    public static AcademicResult Calculate(IEnumerable<decimal> scores, decimal passingScore)
    {
        var values = scores.ToArray();
        if (values.Length == 0)
            return new AcademicResult(0, null, "Sem notas");

        var average = values.Average();
        return new AcademicResult(
            values.Length,
            Math.Round(average, 2, MidpointRounding.AwayFromZero),
            average >= passingScore ? "Aprovado" : "Reprovado");
    }
}

internal static class ValueNormalization
{
    public static string Email(string value) => value.Trim().ToLowerInvariant();
    public static string Cpf(string value) => new(value.Where(char.IsDigit).ToArray());
    public static string Identifier(string value) => value.Trim().ToUpperInvariant();
    public static string Text(string value) => value.Trim();
}
