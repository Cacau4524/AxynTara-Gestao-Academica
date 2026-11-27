using System.ComponentModel.DataAnnotations;
using Sprint3.DTOs;
using Sprint3.Services;
using Sprint3.Validation;

var checks = new (string Name, Action Run)[]
{
    ("Sem notas retorna média nula", () =>
    {
        var result = GradeAverageCalculator.Calculate([], 6m);
        Check.Equal(0, result.AssessmentCount);
        Check.Equal<decimal?>(null, result.AverageScore);
        Check.Equal("Sem notas", result.Result);
    }),
    ("Média no limite resulta em aprovação", () =>
    {
        var result = GradeAverageCalculator.Calculate([5m, 7m], 6m);
        Check.Equal(2, result.AssessmentCount);
        Check.Equal<decimal?>(6m, result.AverageScore);
        Check.Equal("Aprovado", result.Result);
    }),
    ("Média abaixo do limite resulta em reprovação", () =>
    {
        var result = GradeAverageCalculator.Calculate([5m, 5.9m], 6m);
        Check.Equal<decimal?>(5.45m, result.AverageScore);
        Check.Equal("Reprovado", result.Result);
    }),
    ("Média é arredondada para duas casas", () =>
    {
        var result = GradeAverageCalculator.Calculate([7.105m], 6m);
        Check.Equal<decimal?>(7.11m, result.AverageScore);
    }),
    ("CPF válido com pontuação é aceito", () => Check.Cpf("529.982.247-25", true)),
    ("CPF válido sem pontuação é aceito", () => Check.Cpf("52998224725", true)),
    ("CPF com dígito verificador errado é rejeitado", () => Check.Cpf("529.982.247-24", false)),
    ("CPF repetido é rejeitado", () => Check.Cpf("111.111.111-11", false)),
    ("CPF incompleto é rejeitado", () => Check.Cpf("123", false)),
    ("Cadastro válido de aluno passa pela validação", () => Check.ModelValid(new SaveStudentRequest
    {
        FullName = "Ana Silva", Email = "ana@example.com", Cpf = "52998224725", EnrollmentNumber = "A-100"
    })),
    ("E-mail inválido de aluno é rejeitado", () => Check.ModelInvalid(new SaveStudentRequest
    {
        FullName = "Ana Silva", Email = "inválido", Cpf = "52998224725", EnrollmentNumber = "A-100"
    })),
    ("Nome vazio de aluno é rejeitado", () => Check.ModelInvalid(new SaveStudentRequest
    {
        Email = "ana@example.com", Cpf = "52998224725", EnrollmentNumber = "A-100"
    })),
    ("CPF inválido no cadastro é rejeitado", () => Check.ModelInvalid(new SaveStudentRequest
    {
        FullName = "Ana Silva", Email = "ana@example.com", Cpf = "52998224724", EnrollmentNumber = "A-100"
    })),
    ("Código disciplinar dentro do limite é aceito", () => Check.ModelValid(new SaveDisciplineRequest { Name = "Matemática", Code = "MAT101" })),
    ("Código disciplinar vazio é rejeitado", () => Check.ModelInvalid(new SaveDisciplineRequest { Name = "Matemática" })),
    ("Ano letivo mínimo é aceito", () => Check.ModelValid(new SaveSchoolClassRequest { Name = "Turma A", AcademicYear = 2000, DisciplineId = 1, ProfessorId = 1 })),
    ("Ano letivo fora do limite é rejeitado", () => Check.ModelInvalid(new SaveSchoolClassRequest { Name = "Turma A", AcademicYear = 2101, DisciplineId = 1, ProfessorId = 1 })),
    ("Nota zero é aceita", () => Check.ModelValid(new SaveGradeRequest { EnrollmentId = 1, AssessmentName = "Prova", Value = 0m })),
    ("Nota dez é aceita", () => Check.ModelValid(new SaveGradeRequest { EnrollmentId = 1, AssessmentName = "Prova", Value = 10m })),
    ("Nota abaixo de zero é rejeitada", () => Check.ModelInvalid(new SaveGradeRequest { EnrollmentId = 1, AssessmentName = "Prova", Value = -0.01m })),
    ("Nota acima de dez é rejeitada", () => Check.ModelInvalid(new SaveGradeRequest { EnrollmentId = 1, AssessmentName = "Prova", Value = 10.01m })),
    ("Senha de acesso com menos de oito caracteres é rejeitada", () => Check.ModelInvalid(new LoginRequest { Email = "ana@example.com", Password = "curta" })),
    ("Senha de conta docente com menos de doze caracteres é rejeitada", () => Check.ModelInvalid(new CreateProfessorAccountRequest { Email = "ana@example.com", Password = "senha-curta", ProfessorId = 1 }))
};

var failures = 0;
foreach (var check in checks)
{
    try
    {
        check.Run();
        Console.WriteLine($"PASS {check.Name}");
    }
    catch (Exception exception)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {check.Name}: {exception.Message}");
    }
}

Console.WriteLine($"{checks.Length - failures}/{checks.Length} verificações passaram.");
return failures == 0 ? 0 : 1;

static class Check
{
    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"Esperado: {Convert.ToString(expected) ?? "<null>"}; obtido: {Convert.ToString(actual) ?? "<null>"}.");
    }

    public static void Cpf(string value, bool expectedValid)
    {
        var result = new CpfAttribute().GetValidationResult(value, new ValidationContext(new object()));
        var actualValid = result is null;
        if (actualValid != expectedValid)
            throw new InvalidOperationException($"Esperado válido={expectedValid}; obtido válido={actualValid}.");
    }

    public static void ModelValid(object model) => Model(model, expectedValid: true);

    public static void ModelInvalid(object model) => Model(model, expectedValid: false);

    private static void Model(object model, bool expectedValid)
    {
        var errors = new List<ValidationResult>();
        var actualValid = Validator.TryValidateObject(model, new ValidationContext(model), errors, validateAllProperties: true);
        if (actualValid != expectedValid)
            throw new InvalidOperationException($"Esperado válido={expectedValid}; obtido válido={actualValid}. Erros: {string.Join("; ", errors.Select(error => error.ErrorMessage))}");
    }
}
