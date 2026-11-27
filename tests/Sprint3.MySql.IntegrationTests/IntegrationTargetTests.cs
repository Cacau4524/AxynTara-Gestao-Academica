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

        Console.WriteLine($"{checks.Length + schemaChecks.Length - failures}/{checks.Length + schemaChecks.Length} target-safety checks passed.");
        return failures == 0 ? 0 : 1;
    }

    private static string Valid(string server, string database = IntegrationTarget.ExpectedDatabase,
        string user = IntegrationTarget.ExpectedUser, string password = "unused-self-test-only") =>
        $"Server={server};Port=3306;Database={database};User ID={user};Password={password};";
}
