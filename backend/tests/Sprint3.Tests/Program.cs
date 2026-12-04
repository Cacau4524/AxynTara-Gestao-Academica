using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Sprint3.DTOs;
using Sprint3.Models;
using Sprint3.Security;
using Sprint3.Services;
using System.IdentityModel.Tokens.Jwt;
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
    ("Senha de conta docente com menos de doze caracteres é rejeitada", () => Check.ModelInvalid(new CreateProfessorAccountRequest { Email = "ana@example.com", Password = "senha-curta", ProfessorId = 1 })),
    ("Token de administrador valida assinatura, emissor, público e papel", () =>
    {
        var (login, options) = Tokens.Create(new UserAccount { Id = 7, Email = "admin@example.com", PasswordHash = "hash", Role = UserRoles.Admin });
        var principal = Tokens.Validate(login.AccessToken, options);
        Check.Equal("Admin", principal.FindFirst(ClaimTypes.Role)?.Value);
        Check.Equal("admin@example.com", principal.FindFirst(ClaimTypes.Email)?.Value);
        Check.Equal(7, int.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)!.Value));
    }),
    ("Token docente inclui o vínculo do professor", () =>
    {
        var (login, options) = Tokens.Create(new UserAccount { Id = 9, Email = "teacher@example.com", PasswordHash = "hash", Role = UserRoles.Professor, ProfessorId = 42 });
        var principal = Tokens.Validate(login.AccessToken, options);
        Check.Equal("Professor", principal.FindFirst(ClaimTypes.Role)?.Value);
        Check.Equal("42", principal.FindFirst(UserClaims.ProfessorId)?.Value);
        Check.Equal(options.ExpirationMinutes, (int)Math.Round((login.ExpiresAtUtc - DateTime.UtcNow).TotalMinutes));
    }),
    ("Escopo de administrador é global", () =>
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, UserRoles.Admin)], "test"));
        Check.Equal<int?>(null, UserScope.ProfessorId(principal));
    }),
    ("Escopo docente lê o identificador da própria conta", () =>
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.Role, UserRoles.Professor), new Claim(UserClaims.ProfessorId, "42")
        ], "test"));
        Check.Equal<int?>(42, UserScope.ProfessorId(principal));
    }),
    ("Token docente sem vínculo é negado", () =>
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, UserRoles.Professor)], "test"));
        Check.Throws<DomainException>(() => UserScope.ProfessorId(principal), exception => Check.Equal(403, exception.StatusCode));
    }),
    ("Chave JWT vazia é rejeitada", () => Check.Equal(false, JwtOptions.IsSigningKeyValid(string.Empty))),
    ("Chave JWT abaixo de 32 bytes é rejeitada", () => Check.Equal(false, JwtOptions.IsSigningKeyValid(new string('x', 31)))),
    ("Chave JWT com 32 bytes é aceita", () => Check.Equal(true, JwtOptions.IsSigningKeyValid(new string('x', 32))))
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

    public static void Throws<TException>(Action action, Action<TException> verify) where TException : Exception
    {
        try { action(); }
        catch (TException exception) { verify(exception); return; }
        throw new InvalidOperationException($"Era esperado {typeof(TException).Name}.");
    }

    private static void Model(object model, bool expectedValid)
    {
        var errors = new List<ValidationResult>();
        var actualValid = Validator.TryValidateObject(model, new ValidationContext(model), errors, validateAllProperties: true);
        if (actualValid != expectedValid)
            throw new InvalidOperationException($"Esperado válido={expectedValid}; obtido válido={actualValid}. Erros: {string.Join("; ", errors.Select(error => error.ErrorMessage))}");
    }
}

static class Tokens
{
    public static (LoginResponse Login, JwtOptions Options) Create(UserAccount account)
    {
        var options = new JwtOptions
        {
            Issuer = "sprint3-tests",
            Audience = "sprint3-tests-client",
            SigningKey = new string('k', 48),
            ExpirationMinutes = 60
        };
        var login = new JwtTokenService(Options.Create(options)).CreateToken(account);
        return (login, options);
    }

    public static ClaimsPrincipal Validate(string token, JwtOptions options)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey));
        var validation = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = options.Issuer,
            ValidateAudience = true,
            ValidAudience = options.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        return new JwtSecurityTokenHandler().ValidateToken(token, validation, out _);
    }
}
