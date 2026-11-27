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

        Console.WriteLine($"{checks.Length - failures}/{checks.Length} target-safety checks passed.");
        return failures == 0 ? 0 : 1;
    }

    private static string Valid(string server, string database = IntegrationTarget.ExpectedDatabase,
        string user = IntegrationTarget.ExpectedUser, string password = "unused-self-test-only") =>
        $"Server={server};Port=3306;Database={database};User ID={user};Password={password};";
}
