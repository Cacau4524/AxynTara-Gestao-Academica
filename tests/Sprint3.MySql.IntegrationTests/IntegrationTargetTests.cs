using System.ComponentModel.DataAnnotations;
using Sprint3.Validation;

internal static class IntegrationTargetTests
{
    public static int Run()
    {
        var checks = new (string Name, string? ConnectionString, bool Expected)[]
        {
            ("accepts the dedicated local schema and least-privilege user", Valid("127.0.0.1"), true),
            ("accepts localhost", Valid("localhost"), true),
            ("rejects the application schema", Valid("127.0.0.1", database: "academic_management"), false),
            ("rejects a remote host", Valid("db.example.com"), false),
            ("rejects the root user", Valid("127.0.0.1", user: "root"), false),
            ("rejects an empty password", Valid("127.0.0.1", password: ""), false),
            ("rejects a malformed connection string", "not-a-connection-string", false),
            ("rejects missing configuration", null, false)
        };

        var failures = 0;
        foreach (var check in checks)
        {
            var actual = IntegrationTarget.TryCreate(check.ConnectionString, out _, out _);
            if (actual == check.Expected)
                Console.WriteLine($"PASS {check.Name}");
            else
            {
                failures++;
                Console.Error.WriteLine($"FAIL {check.Name}");
            }
        }

        var schemaChecks = new (string Name, string[] Tables, IntegrationSchemaState Expected)[]
        {
            ("allows migrations on an empty schema", [], IntegrationSchemaState.Fresh),
            ("recognizes the complete project schema", ["people", "disciplines", "school_classes", "enrollments", "grades", "user_accounts", "__EFMigrationsHistory"], IntegrationSchemaState.ExistingProjectSchema),
            ("rejects a schema with an unrelated table", ["people", "disciplines", "school_classes", "enrollments", "grades", "user_accounts", "__EFMigrationsHistory", "customer_data"], IntegrationSchemaState.Unsafe),
            ("rejects a partially created schema", ["people", "grades"], IntegrationSchemaState.Unsafe),
            ("rejects case-insensitive duplicate table names", ["people", "PEOPLE"], IntegrationSchemaState.Unsafe)
        };

        foreach (var check in schemaChecks)
        {
            var actual = IntegrationSchemaPolicy.Assess(check.Tables);
            if (actual == check.Expected)
                Console.WriteLine($"PASS {check.Name}");
            else
            {
                failures++;
                Console.Error.WriteLine($"FAIL {check.Name}: expected {check.Expected}, got {actual}");
            }
        }

        var data = new IntegrationDataFactory();
        var cpf1 = data.Student("cpf-a").Cpf;
        var cpf2 = data.Professor("cpf-b").Cpf;
        Check("generates an accepted 11-digit CPF", cpf1.Length == 11 &&
            new CpfAttribute().GetValidationResult(cpf1, new ValidationContext(new object())) is null);
        Check("generates different CPF values for separate people", cpf1 != cpf2);

        var total = checks.Length + schemaChecks.Length + 2;
        Console.WriteLine($"{total - failures}/{total} integration-safety checks passed.");
        return failures == 0 ? 0 : 1;

        void Check(string name, bool passed)
        {
            if (passed)
                Console.WriteLine($"PASS {name}");
            else
            {
                failures++;
                Console.Error.WriteLine($"FAIL {name}");
            }
        }
    }

    private static string Valid(string server, string database = IntegrationTarget.ExpectedDatabase,
        string user = IntegrationTarget.ExpectedUser, string password = "unused-self-test-only") =>
        $"Server={server};Port=3306;Database={database};User ID={user};Password={password};";
}
